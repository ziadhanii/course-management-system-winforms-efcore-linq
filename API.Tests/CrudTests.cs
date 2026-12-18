using System.Net;
using API.Auth;
using System.Security.Cryptography;
using System.Net.Http.Json;
using System.Text.Json;
using DataAccess.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Xunit;

namespace API.Tests;

public sealed partial class CrudTests
{
    [Fact]
    public async Task CreatesReadsUpdatesAndDeletesAllSixResources()
    {
        using var app = new TestApplication();
        app.UseKestrel(0);
        using var client = app.CreateClient();
        await app.CreateDatabaseAsync();
        await app.CreateUserAsync("curator@example.test", Roles.Admin);
        await SignInAsync(client, "curator@example.test");

        var department = await CreateAsync(client, "departments", new { name = "Test Department", location = "A" });
        var instructor = await CreateAsync(client, "instructors", new { firstName = "Test", lastName = "Instructor", departmentId = department.Id });
        var student = await CreateAsync(client, "students", new { firstName = "Test", lastName = "Student" });
        var course = await CreateAsync(client, "courses", new { name = "Test Course", duration = 10, departmentId = department.Id, instructorId = instructor.Id });
        var session = await CreateAsync(client, "course-sessions", new { title = "Test Session", date = "2026-12-18", courseId = course.Id, instructorId = instructor.Id });
        var enrollmentUrl = $"/api/courses/{course.Id}/students/{student.Id}";
        using var enrolled = await client.PutAsync(enrollmentUrl, null);
        Assert.Equal(HttpStatusCode.NoContent, enrolled.StatusCode);
        var attendance = await CreateAsync(client, "attendance", new { courseSessionId = session.Id, studentId = student.Id });

        await UpdateAsync(client, department.Url, new { name = "Renamed Department", location = "B", managerId = instructor.Id }, "name", "Renamed Department");
        await UpdateAsync(client, instructor.Url, new { firstName = "Updated", lastName = "Instructor", departmentId = department.Id }, "firstName", "Updated");
        await UpdateAsync(client, student.Url, new { firstName = "Updated", lastName = "Student" }, "firstName", "Updated");
        await UpdateAsync(client, course.Url, new { name = "Renamed Course", duration = 15, departmentId = department.Id, instructorId = instructor.Id }, "name", "Renamed Course");
        await UpdateAsync(client, session.Url, new { title = "Renamed Session", date = "2026-12-19", courseId = course.Id, instructorId = instructor.Id }, "title", "Renamed Session");
        await UpdateAsync(client, attendance.Url, new { grade = 90, notes = "Updated" }, "notes", "Updated");

        var attendancePage = await client.GetFromJsonAsync<JsonElement>($"/api/attendance?courseSessionId={session.Id}");
        Assert.Equal(attendance.Id, attendancePage.GetProperty("items")[0].GetProperty("id").GetInt32());
        var sessionPage = await client.GetFromJsonAsync<JsonElement>($"/api/course-sessions?courseId={course.Id}");
        Assert.Equal(session.Id, sessionPage.GetProperty("items")[0].GetProperty("id").GetInt32());

        using var conflict = await client.DeleteAsync(session.Url);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
        using var duplicate = await client.PostAsJsonAsync("/api/attendance", new { courseSessionId = session.Id, studentId = student.Id });
        Assert.Equal(HttpStatusCode.Conflict, duplicate.StatusCode);

        await UpdateAsync(client, department.Url, new { name = "Renamed Department", location = "B" }, "name", "Renamed Department");
        using var unenrolled = await client.DeleteAsync(enrollmentUrl);
        Assert.Equal(HttpStatusCode.NoContent, unenrolled.StatusCode);
        foreach (var url in new[] { attendance.Url, session.Url, course.Url, student.Url, instructor.Url, department.Url })
        {
            using var deleted = await client.DeleteAsync(url);
            Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
            using var missing = await client.GetAsync(url);
            Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
            Assert.Equal("application/problem+json", missing.Content.Headers.ContentType?.MediaType);
        }
    }

    [Fact]
    public async Task ListsArePagedAndFailuresUseProblemDetails()
    {
        using var app = new TestApplication();
        app.UseKestrel(0);
        using var client = app.CreateClient();
        await app.CreateDatabaseAsync();
        await app.CreateUserAsync("curator@example.test", Roles.Admin);
        await SignInAsync(client, "curator@example.test");

        foreach (var resource in new[] { "courses", "course-sessions", "departments", "instructors", "students", "attendance" })
        {
            var firstPage = await client.GetFromJsonAsync<JsonElement>($"/api/{resource}?page=1&pageSize=1");
            var secondPage = await client.GetFromJsonAsync<JsonElement>($"/api/{resource}?page=2&pageSize=1");
            Assert.Equal(1, firstPage.GetProperty("items").GetArrayLength());
            Assert.True(firstPage.GetProperty("totalCount").GetInt32() > 1);
            Assert.Equal(1, firstPage.GetProperty("items")[0].GetProperty("id").GetInt32());
            Assert.Equal(2, secondPage.GetProperty("items")[0].GetProperty("id").GetInt32());
        }

        using var invalidQuery = await client.GetAsync("/api/students?pageSize=101");
        using var invalidBody = await client.PostAsJsonAsync("/api/courses", new { name = "" });
        using var invalidAttendance = await client.PostAsJsonAsync("/api/attendance", new { courseSessionId = 1, studentId = 1, notes = new string('a', 501) });
        foreach (var response in new[] { invalidQuery, invalidBody, invalidAttendance })
        {
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            var validation = await response.Content.ReadFromJsonAsync<JsonElement>();
            Assert.True(validation.GetProperty("errors").EnumerateObject().Any());
        }
    }

    private static async Task<(Uri Url, int Id)> CreateAsync(HttpClient client, string resource, object request)
    {
        using var created = await client.PostAsJsonAsync($"/api/{resource}", request);
        Assert.True(created.StatusCode == HttpStatusCode.Created, await created.Content.ReadAsStringAsync());
        var id = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetInt32();
        var location = created.Headers.Location;
        Assert.NotNull(location);
        var item = await client.GetFromJsonAsync<JsonElement>(location);
        Assert.Equal(id, item.GetProperty("id").GetInt32());
        return (location, id);
    }

    private static async Task UpdateAsync(HttpClient client, Uri url, object request, string property, string expected)
    {
        using var updated = await client.PutAsJsonAsync(url, request);
        Assert.True(updated.StatusCode == HttpStatusCode.NoContent, await updated.Content.ReadAsStringAsync());
        var item = await client.GetFromJsonAsync<JsonElement>(url);
        Assert.Equal(expected, item.GetProperty(property).GetString());
    }

    private sealed class TestApplication : WebApplicationFactory<Program>
    {
        private readonly string authDatabase = $"Data Source=auth-{Guid.NewGuid():N};Mode=Memory;Cache=Shared";
        private readonly string courseDatabase = $"Data Source=course-{Guid.NewGuid():N};Mode=Memory;Cache=Shared;Foreign Keys=True";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseSetting("ConnectionStrings:CourseManagement", "Unused by SQLite tests");
            builder.UseSetting("Jwt:Key", Convert.ToHexString(RandomNumberGenerator.GetBytes(48)));
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<AuthDbContext>>();
                services.AddKeyedSingleton("course-anchor", (_, _) => Open(courseDatabase));
                services.AddKeyedSingleton("auth-anchor", (_, _) => Open(authDatabase));
                services.AddDbContext<AppDbContext>(options => options.UseSqlite(courseDatabase));
                services.AddDbContext<AuthDbContext>(options => options.UseSqlite(authDatabase));
            });
        }

        public async Task CreateDatabaseAsync()
        {
            _ = Services.GetRequiredKeyedService<SqliteConnection>("course-anchor");
            _ = Services.GetRequiredKeyedService<SqliteConnection>("auth-anchor");
            using var scope = Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreatedAsync();
            await scope.ServiceProvider.GetRequiredService<AuthDbContext>().Database.EnsureCreatedAsync();
        }

        public async Task CreateUserAsync(string email, string role, int? instructorId = null)
        {
            using var scope = Services.CreateScope();
            var auth = scope.ServiceProvider.GetRequiredService<AuthService>();
            var (_, result) = await auth.CreateAsync(email, TestPassword, role, instructorId, CancellationToken.None);
            Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(x => x.Description)));
        }

        public async Task LinkStudentAsync(string email, int studentId)
        {
            using var scope = Services.CreateScope();
            var users = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<AppUser>>();
            var user = await users.FindByEmailAsync(email);
            Assert.NotNull(user);
            user.StudentId = studentId;
            Assert.True((await users.UpdateAsync(user)).Succeeded);
        }

        private static SqliteConnection Open(string connectionString)
        {
            var connection = new SqliteConnection(connectionString);
            connection.Open();
            return connection;
        }
    }
}
