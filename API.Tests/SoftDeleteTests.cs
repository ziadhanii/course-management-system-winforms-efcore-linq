using API.Auth;
using DataAccess.Context;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace API.Tests;

public sealed partial class CrudTests
{
    [Fact]
    public async Task AllDeletesRetainRowsAndAdminRestoresThem()
    {
        using var app = new TestApplication();
        app.UseKestrel(0);
        using var admin = app.CreateClient();
        using var instructor = app.CreateClient();
        await app.CreateDatabaseAsync();
        await app.CreateUserAsync("soft-admin@example.test", Roles.Admin);
        await app.CreateUserAsync("soft-instructor@example.test", Roles.Instructor, 1);
        await SignInAsync(admin, "soft-admin@example.test");
        await SignInAsync(instructor, "soft-instructor@example.test");

        var department = await CreateAsync(admin, "departments", new { name = "Restore Department" });
        var teacher = await CreateAsync(admin, "instructors", new { firstName = "Restore", lastName = "Instructor", departmentId = department.Id });
        var student = await CreateAsync(admin, "students", new { firstName = "Restore", lastName = "Student" });
        var course = await CreateAsync(admin, "courses", new { name = "Restore Course", duration = 20, departmentId = department.Id, instructorId = teacher.Id });
        var session = await CreateAsync(admin, "course-sessions", new { courseId = course.Id, instructorId = teacher.Id, title = "Restore Session", date = "2026-12-18" });
        var enrollmentPath = $"/api/courses/{course.Id}/students/{student.Id}";
        await CheckAsync(admin, HttpMethod.Put, enrollmentPath, 204);
        var attendance = await CreateAsync(admin, "attendance", new { courseSessionId = session.Id, studentId = student.Id, grade = 93 });

        await CheckAsync(admin, HttpMethod.Delete, course.Url.AbsolutePath, 409);
        await CheckAsync(admin, HttpMethod.Delete, session.Url.AbsolutePath, 409);
        await CheckAsync(admin, HttpMethod.Delete, teacher.Url.AbsolutePath, 409);
        await CheckAsync(admin, HttpMethod.Delete, department.Url.AbsolutePath, 409);
        await CheckAsync(admin, HttpMethod.Delete, enrollmentPath, 204);
        var roster = await CheckAsync(admin, HttpMethod.Get, $"/api/courses/{course.Id}/students", 200);
        Assert.Equal(0, roster.GetProperty("totalCount").GetInt32());
        await CheckAsync(admin, HttpMethod.Get, attendance.Url.AbsolutePath, 200);
        await CheckAsync(admin, HttpMethod.Delete, student.Url.AbsolutePath, 409);
        await CheckEnrollmentFlagAsync(app, course.Id, student.Id, true);
        await CheckAsync(admin, HttpMethod.Put, enrollmentPath, 204);
        await CheckEnrollmentFlagAsync(app, course.Id, student.Id, false);
        await CheckAsync(admin, HttpMethod.Delete, enrollmentPath, 204);

        var resources = new[] { attendance, session, course, teacher, department, student };
        foreach (var item in resources)
        {
            await CheckAsync(admin, HttpMethod.Delete, item.Url.AbsolutePath, 204);
            await CheckAsync(admin, HttpMethod.Get, item.Url.AbsolutePath, 404);
            var list = await CheckAsync(admin, HttpMethod.Get, $"{item.Url.AbsolutePath[..item.Url.AbsolutePath.LastIndexOf('/')]}?pageSize=100", 200);
            Assert.DoesNotContain(list.GetProperty("items").EnumerateArray(), x => x.GetProperty("id").GetInt32() == item.Id);
        }
        await CheckFlagsAsync(true);
        await CheckAsync(instructor, HttpMethod.Put, $"{attendance.Url.AbsolutePath}/restore", 403);
        await CheckAsync(admin, HttpMethod.Put, $"{attendance.Url.AbsolutePath}/restore", 409);
        await CheckAsync(admin, HttpMethod.Put, "/api/courses/2147483647/restore", 404);

        foreach (var item in resources.Reverse())
        {
            await CheckAsync(admin, HttpMethod.Put, $"{item.Url.AbsolutePath}/restore", 204);
            await CheckAsync(admin, HttpMethod.Get, item.Url.AbsolutePath, 200);
        }
        await CheckFlagsAsync(false);
        await CheckEnrollmentFlagAsync(app, course.Id, student.Id, true);
        var restored = await CheckAsync(admin, HttpMethod.Get, attendance.Url.AbsolutePath, 200);
        Assert.Equal(93, restored.GetProperty("grade").GetInt32());

        async Task CheckFlagsAsync(bool expected)
        {
            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await FlagAsync(db.CourseSessionAttendances.IgnoreQueryFilters().Where(x => x.Id == attendance.Id));
            await FlagAsync(db.CourseSessions.IgnoreQueryFilters().Where(x => x.Id == session.Id));
            await FlagAsync(db.Courses.IgnoreQueryFilters().Where(x => x.Id == course.Id));
            await FlagAsync(db.Instructors.IgnoreQueryFilters().Where(x => x.Id == teacher.Id));
            await FlagAsync(db.Departments.IgnoreQueryFilters().Where(x => x.Id == department.Id));
            await FlagAsync(db.Students.IgnoreQueryFilters().Where(x => x.Id == student.Id));

            async Task FlagAsync<TEntity>(IQueryable<TEntity> query) where TEntity : class, ISoftDeletable
            {
                var retained = await query.SingleAsync();
                Assert.Equal(expected, retained.IsDeleted);
                output.WriteLine($"DB {typeof(TEntity).Name}: original row retained, IsDeleted={retained.IsDeleted}");
            }
        }
    }

    private async Task CheckEnrollmentFlagAsync(TestApplication app, int courseId, int studentId, bool expected)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var retained = await db.CourseStudents.IgnoreQueryFilters().SingleAsync(x => x.CourseId == courseId && x.StudentId == studentId);
        Assert.Equal(expected, retained.IsDeleted);
        output.WriteLine($"DB CourseStudent: original composite row retained, IsDeleted={retained.IsDeleted}");
    }
}
