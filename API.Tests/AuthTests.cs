using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using API.Auth;
using Xunit;
using Xunit.Abstractions;

namespace API.Tests;

public sealed partial class CrudTests(ITestOutputHelper output)
{
    private static readonly string TestPassword = "Sample-test-only-" + Guid.NewGuid().ToString("N") + "!7";
    private const string StudentEmail = "student@example.test";

    [Fact]
    public async Task AuthenticationWorksOverKestrel()
    {
        using var app = new TestApplication();
        app.UseKestrel(0);
        using var anonymous = app.CreateClient();
        using var student = app.CreateClient();
        using var admin = app.CreateClient();
        await app.CreateDatabaseAsync();

        var credentials = new { email = StudentEmail, password = TestPassword, role = Roles.Admin, studentId = 1 };
        var account = await CheckAsync(anonymous, HttpMethod.Post, "/api/auth/register", 201, credentials);
        Assert.Equal(Roles.Student, account.GetProperty("roles")[0].GetString());
        await CheckAsync(anonymous, HttpMethod.Post, "/api/auth/register", 409, credentials);
        await CheckAsync(anonymous, HttpMethod.Post, "/api/auth/login", 401, new { email = StudentEmail, password = "Wrong-password!7" });
        var tokens = await SignInAsync(student, StudentEmail);
        await CheckAsync(student, HttpMethod.Get, "/api/auth/me", 200);
        await CheckAsync(student, HttpMethod.Get, "/api/students/me", 404);
        await CheckAsync(anonymous, HttpMethod.Get, "/api/auth/me", 401);
        anonymous.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "not-a-jwt");
        await CheckAsync(anonymous, HttpMethod.Get, "/api/auth/me", 401);
        anonymous.DefaultRequestHeaders.Authorization = null;
        await CheckAsync(student, HttpMethod.Get, "/api/students", 403);
        await app.CreateUserAsync("admin@example.test", Roles.Admin);
        await SignInAsync(admin, "admin@example.test");
        await CheckAsync(admin, HttpMethod.Get, "/api/students", 200);

        var refresh = new { refreshToken = tokens.RefreshToken };
        var rotated = await CheckAsync(anonymous, HttpMethod.Post, "/api/auth/refresh", 200, refresh);
        await CheckAsync(anonymous, HttpMethod.Post, "/api/auth/refresh", 401, refresh);
        var replacement = new { refreshToken = rotated.GetProperty("refreshToken").GetString() };
        await CheckAsync(anonymous, HttpMethod.Post, "/api/auth/revoke-refresh-token", 204, replacement);
        await CheckAsync(anonymous, HttpMethod.Post, "/api/auth/refresh", 401, replacement);

        var swagger = await CheckAsync(anonymous, HttpMethod.Get, "/swagger/v1/swagger.json", 200);
        Assert.Equal("bearer", swagger.GetProperty("components").GetProperty("securitySchemes")
            .GetProperty("Bearer").GetProperty("scheme").GetString());
        Assert.True(swagger.GetProperty("paths").GetProperty("/api/attendance").GetProperty("get").TryGetProperty("security", out _));
        Assert.False(swagger.GetProperty("paths").GetProperty("/api/courses").GetProperty("get").TryGetProperty("security", out _));
    }

    [Fact]
    public async Task RoleAndOwnershipMatrixOverKestrel()
    {
        using var app = new TestApplication();
        app.UseKestrel(0);
        using var admin = app.CreateClient();
        using var instructor = app.CreateClient();
        using var student = app.CreateClient();
        await app.CreateDatabaseAsync();
        await app.CreateUserAsync("admin@example.test", Roles.Admin);
        await app.CreateUserAsync("instructor@example.test", Roles.Instructor, 1);
        await app.CreateUserAsync(StudentEmail, Roles.Student);
        await app.LinkStudentAsync(StudentEmail, 1);
        var adminTokens = await SignInAsync(admin, "admin@example.test");
        var instructorTokens = await SignInAsync(instructor, "instructor@example.test");
        var studentTokens = await SignInAsync(student, StudentEmail);
        output.WriteLine("MATRIX | POST /api/auth/login | 200 | 200 | 200");
        var accounts = new[] { (admin, adminTokens, "extra-admin@example.test"),
            (instructor, instructorTokens, "extra-instructor@example.test"), (student, studentTokens, "extra-student@example.test") };
        foreach (var (client, tokens, email) in accounts)
        {
            var created = await CheckAsync(client, HttpMethod.Post, "/api/auth/register", 201, new { email, password = TestPassword });
            Assert.Equal(Roles.Student, created.GetProperty("roles")[0].GetString());
            var rotated = await CheckAsync(client, HttpMethod.Post, "/api/auth/refresh", 200, new { refreshToken = tokens.RefreshToken });
            await CheckAsync(client, HttpMethod.Post, "/api/auth/revoke-refresh-token", 204,
                new { refreshToken = rotated.GetProperty("refreshToken").GetString() });
        }
        output.WriteLine("MATRIX | POST /api/auth/register | 201 | 201 | 201");
        output.WriteLine("MATRIX | POST /api/auth/refresh | 200 | 200 | 200");
        output.WriteLine("MATRIX | POST /api/auth/revoke-refresh-token | 204 | 204 | 204");
        using var guest = app.CreateClient();
        await CheckAsync(guest, HttpMethod.Get, "/api/courses", 200);
        await CheckAsync(guest, HttpMethod.Get, "/api/departments", 200);
        await CheckAsync(guest, HttpMethod.Get, "/api/course-sessions", 401);
        await CheckAsync(guest, HttpMethod.Get, "/api/attendance", 401);

        async Task RowAsync(HttpMethod method, string path, int adminStatus, int instructorStatus, int studentStatus,
            object? body = null, object? instructorBody = null)
        {
            await CheckAsync(student, method, path, studentStatus, body);
            await CheckAsync(instructor, method, path, instructorStatus, instructorBody ?? body);
            await CheckAsync(admin, method, path, adminStatus, body);
            output.WriteLine($"MATRIX | {method} {path} | {adminStatus} | {instructorStatus} | {studentStatus}");
        }

        foreach (var resource in new[] { "courses", "departments", "course-sessions", "attendance" })
        {
            await RowAsync(HttpMethod.Get, $"/api/{resource}", 200, 200, 200);
            await RowAsync(HttpMethod.Get, $"/api/{resource}/1", 200, 200, 200);
        }
        foreach (var resource in new[] { "instructors", "students" })
        {
            await RowAsync(HttpMethod.Get, $"/api/{resource}", 200, 403, 403);
            await RowAsync(HttpMethod.Get, $"/api/{resource}/1", 200, 403, 403);
        }
        await RowAsync(HttpMethod.Get, "/api/courses/1/students", 200, 200, 403);
        await RowAsync(HttpMethod.Get, "/api/students/me", 403, 403, 200);
        await RowAsync(HttpMethod.Get, "/api/students/me/courses", 403, 403, 200);
        var ownCourses = await CheckAsync(student, HttpMethod.Get, "/api/students/me/courses", 200);
        Assert.Equal(new[] { 1, 2, 4 }, ownCourses.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("id").GetInt32()));
        await RowAsync(HttpMethod.Put, "/api/students/me", 405, 405, 405, new { firstName = "Test", lastName = "Student", phone = "" });
        await RowAsync(HttpMethod.Get, "/api/auth/me", 200, 200, 200);
        await RowAsync(HttpMethod.Put, "/api/courses/1/students/10", 204, 403, 403);
        await RowAsync(HttpMethod.Delete, "/api/courses/1/students/10", 204, 403, 403);

        foreach (var (resource, body) in new (string, object)[]
        {
            ("departments", new { name = "Temporary Department", location = "" }),
            ("instructors", new { firstName = "Temporary", lastName = "Instructor", departmentId = 1 }),
            ("students", new { firstName = "Temporary", lastName = "Student" }),
            ("courses", new { name = "Temporary Course", duration = 10, departmentId = 1, instructorId = 1 })
        })
        {
            var route = $"/api/{resource}";
            await CheckAsync(student, HttpMethod.Post, route, 403, body);
            await CheckAsync(instructor, HttpMethod.Post, route, 403, body);
            var created = await CheckAsync(admin, HttpMethod.Post, route, 201, body);
            var id = created.GetProperty("id").GetInt32();
            output.WriteLine($"MATRIX | POST {route} | 201 | 403 | 403");
            await RowAsync(HttpMethod.Put, $"{route}/{id}", 204, 403, 403, body);
            await RowAsync(HttpMethod.Delete, $"{route}/{id}", 204, 403, 403);
        }

        var sessionBody = new { title = "Authorization Matrix Session", date = "2026-12-18", courseId = 1, instructorId = 1 };
        await CheckAsync(student, HttpMethod.Post, "/api/course-sessions", 403, sessionBody);
        var instructorSession = await CheckAsync(instructor, HttpMethod.Post, "/api/course-sessions", 201, sessionBody);
        var adminSession = await CheckAsync(admin, HttpMethod.Post, "/api/course-sessions", 201, sessionBody);
        output.WriteLine("MATRIX | POST /api/course-sessions | 201 | 201 | 403");
        var instructorSessionPath = $"/api/course-sessions/{instructorSession.GetProperty("id").GetInt32()}";
        var adminSessionId = adminSession.GetProperty("id").GetInt32();
        await RowAsync(HttpMethod.Put, instructorSessionPath, 204, 204, 403, sessionBody);
        await CheckAsync(student, HttpMethod.Delete, instructorSessionPath, 403);
        await CheckAsync(instructor, HttpMethod.Delete, instructorSessionPath, 204);
        output.WriteLine("MATRIX | DELETE /api/course-sessions/{id} | 204 | 204 | 403 (Admin verified below)");

        var a1 = new { courseSessionId = adminSessionId, studentId = 1 };
        var a2 = new { courseSessionId = adminSessionId, studentId = 2 };
        await CheckAsync(student, HttpMethod.Post, "/api/attendance", 403, a1);
        var instructorAttendance = await CheckAsync(instructor, HttpMethod.Post, "/api/attendance", 201, a1);
        var adminAttendance = await CheckAsync(admin, HttpMethod.Post, "/api/attendance", 201, a2);
        output.WriteLine("MATRIX | POST /api/attendance | 201 | 201 | 403");
        var a1Url = $"/api/attendance/{instructorAttendance.GetProperty("id").GetInt32()}";
        var a2Url = $"/api/attendance/{adminAttendance.GetProperty("id").GetInt32()}";
        await RowAsync(HttpMethod.Put, a1Url, 204, 204, 403, new { grade = 90 });
        await CheckAsync(student, HttpMethod.Get, a1Url, 200);
        await CheckAsync(student, HttpMethod.Get, a2Url, 404);
        await CheckAsync(student, HttpMethod.Delete, a1Url, 403);
        await CheckAsync(instructor, HttpMethod.Delete, a1Url, 204);
        await CheckAsync(admin, HttpMethod.Delete, a2Url, 204);
        output.WriteLine("MATRIX | DELETE /api/attendance/{id} | 204 | 204 | 403");
        await CheckAsync(admin, HttpMethod.Delete, $"/api/course-sessions/{adminSessionId}", 204);

        // Actual boundary checks, including 404s for records belonging to someone else.
        await CheckAsync(instructor, HttpMethod.Get, "/api/course-sessions/6", 404);
        await CheckAsync(instructor, HttpMethod.Get, "/api/courses/3/students", 404);
        await CheckAsync(instructor, HttpMethod.Get, "/api/attendance/11", 404);
        await CheckAsync(instructor, HttpMethod.Put, "/api/course-sessions/6", 404, sessionBody);
        await CheckAsync(instructor, HttpMethod.Delete, "/api/attendance/11", 404);
        await CheckAsync(instructor, HttpMethod.Post, "/api/course-sessions", 403,
            new { title = "Outside Assignment", date = "2026-12-18", courseId = 3, instructorId = 1 });
        await CheckAsync(instructor, HttpMethod.Post, "/api/attendance", 400, new { courseSessionId = 1, studentId = 10 });
        await CheckAsync(student, HttpMethod.Get, "/api/course-sessions/6", 404);
        await CheckAsync(student, HttpMethod.Get, "/api/attendance/2", 404);
        var studentAttendance = await CheckAsync(student, HttpMethod.Get, "/api/attendance", 200);
        Assert.All(studentAttendance.GetProperty("items").EnumerateArray(), row =>
            Assert.Equal(1, row.GetProperty("studentId").GetInt32()));
        var instructorSessions = await CheckAsync(instructor, HttpMethod.Get, "/api/course-sessions", 200);
        Assert.All(instructorSessions.GetProperty("items").EnumerateArray(), row =>
            Assert.Equal(1, row.GetProperty("instructorId").GetInt32()));
    }

    private async Task<JsonElement> CheckAsync(HttpClient client, HttpMethod method, string path, int status, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
            request.Content = JsonContent.Create(body);
        using var response = await client.SendAsync(request);
        var payload = await response.Content.ReadAsStringAsync();
        Assert.True((int)response.StatusCode == status, $"{method} {path}: expected {status}, got {(int)response.StatusCode}: {payload}");
        output.WriteLine($"HTTP {method} {path} -> {(int)response.StatusCode}");
        return payload.Length == 0 ? default : JsonSerializer.Deserialize<JsonElement>(payload);
    }

    private async Task<TokenResponse> SignInAsync(HttpClient client, string email)
    {
        var raw = await CheckAsync(client, HttpMethod.Post, "/api/auth/login", 200, new { email, password = TestPassword });
        var tokens = raw.Deserialize<TokenResponse>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
        Assert.NotNull(tokens);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);
        return tokens;
    }
}
