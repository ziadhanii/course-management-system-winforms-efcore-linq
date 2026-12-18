using System.Net.Http.Json;
using API.Auth;
using DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace API.Tests;

public sealed partial class CrudTests
{
    [Fact]
    public async Task AdminInstructorAndStudentCompleteOneCourseJourneyFromEmptyDatabase()
    {
        using var app = new TestApplication();
        app.UseKestrel(0);
        using var admin = app.CreateClient();
        using var instructor = app.CreateClient();
        using var student = app.CreateClient();
        await app.CreateDatabaseAsync();
        using (var scope = app.Services.CreateScope())
        {
            // Remove the sample domain rows from this disposable fixture only.
            var database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await database.CourseSessionAttendances.ExecuteDeleteAsync();
            await database.CourseStudents.ExecuteDeleteAsync();
            await database.CourseSessions.ExecuteDeleteAsync();
            await database.Courses.ExecuteDeleteAsync();
            await database.Students.ExecuteDeleteAsync();
            await database.Instructors.ExecuteDeleteAsync();
            await database.Departments.ExecuteDeleteAsync();
            Assert.Empty(await database.Courses.ToListAsync());
            Assert.Empty(await database.CourseSessions.ToListAsync());
            Assert.Empty(await database.Students.ToListAsync());
            Assert.Empty(await database.CourseSessionAttendances.ToListAsync());
        }

        await app.CreateUserAsync("journey-admin@example.test", Roles.Admin);
        await SignInAsync(admin, "journey-admin@example.test");
        var empty = await CheckAsync(admin, HttpMethod.Get, "/api/courses", 200);
        Assert.Equal(0, empty.GetProperty("totalCount").GetInt32());
        var department = await CheckAsync(admin, HttpMethod.Post, "/api/departments", 201,
            new { name = "Journey Department", location = "Workshop" });
        var departmentId = department.GetProperty("id").GetInt32();
        var teacher = await CheckAsync(admin, HttpMethod.Post, "/api/instructors", 201,
            new { firstName = "Journey", lastName = "Instructor", departmentId });
        var instructorId = teacher.GetProperty("id").GetInt32();
        var course = await CheckAsync(admin, HttpMethod.Post, "/api/courses", 201,
            new { name = "Journey Course", duration = 30, departmentId, instructorId });
        var courseId = course.GetProperty("id").GetInt32();
        var person = await CheckAsync(admin, HttpMethod.Post, "/api/students", 201,
            new { firstName = "Journey", lastName = "Student" });
        var studentId = person.GetProperty("id").GetInt32();
        var peer = await CheckAsync(admin, HttpMethod.Post, "/api/students", 201,
            new { firstName = "Control", lastName = "Student" });
        var peerId = peer.GetProperty("id").GetInt32();
        var session = await CheckAsync(admin, HttpMethod.Post, "/api/course-sessions", 201,
            new { title = "Journey Session", date = "2026-12-18", courseId, instructorId });
        var sessionId = session.GetProperty("id").GetInt32();
        Assert.Equal(instructorId, session.GetProperty("instructorId").GetInt32());
        await CheckAsync(admin, HttpMethod.Put, $"/api/courses/{courseId}/students/{studentId}", 204);
        await CheckAsync(admin, HttpMethod.Put, $"/api/courses/{courseId}/students/{peerId}", 204);

        await app.CreateUserAsync("journey-instructor@example.test", Roles.Instructor, instructorId);
        await SignInAsync(instructor, "journey-instructor@example.test");
        var instructorSessions = await CheckAsync(instructor, HttpMethod.Get, $"/api/course-sessions?courseId={courseId}", 200);
        Assert.Equal(sessionId, Assert.Single(instructorSessions.GetProperty("items").EnumerateArray()).GetProperty("id").GetInt32());
        var roster = await CheckAsync(instructor, HttpMethod.Get, $"/api/courses/{courseId}/students", 200);
        Assert.Equal(new[] { studentId, peerId }, roster.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("id").GetInt32()));
        var attendance = await CheckAsync(instructor, HttpMethod.Post, "/api/attendance", 201,
            new { courseSessionId = sessionId, studentId, grade = 93, notes = "Completed the workshop" });
        var ownAttendanceId = attendance.GetProperty("id").GetInt32();
        var otherAttendance = await CheckAsync(instructor, HttpMethod.Post, "/api/attendance", 201,
            new { courseSessionId = sessionId, studentId = peerId, grade = 61 });
        var otherAttendanceId = otherAttendance.GetProperty("id").GetInt32();

        await CheckAsync(student, HttpMethod.Post, "/api/auth/register", 201,
            new { email = "journey-student@example.test", password = TestPassword });
        await app.LinkStudentAsync("journey-student@example.test", studentId);
        await SignInAsync(student, "journey-student@example.test");
        var enrolledCourses = await CheckAsync(student, HttpMethod.Get, "/api/students/me/courses", 200);
        Assert.Equal(courseId, Assert.Single(enrolledCourses.GetProperty("items").EnumerateArray()).GetProperty("id").GetInt32());
        var studentSession = await CheckAsync(student, HttpMethod.Get, $"/api/course-sessions/{sessionId}", 200);
        Assert.Equal("Journey Session", studentSession.GetProperty("title").GetString());
        var studentAttendance = await CheckAsync(student, HttpMethod.Get, $"/api/attendance?courseSessionId={sessionId}", 200);
        Assert.Equal(ownAttendanceId, Assert.Single(studentAttendance.GetProperty("items").EnumerateArray()).GetProperty("id").GetInt32());
        var own = await CheckAsync(student, HttpMethod.Get, $"/api/attendance/{ownAttendanceId}", 200);
        Assert.Equal(93, own.GetProperty("grade").GetInt32());
        Assert.Equal("Completed the workshop", own.GetProperty("notes").GetString());
        await CheckAsync(student, HttpMethod.Get, $"/api/attendance/{otherAttendanceId}", 404);
        output.WriteLine("Journey student saw exactly one mark, grade 93; the second student's record was not visible.");

        await CheckAsync(admin, HttpMethod.Put, $"/api/courses/{courseId}", 204,
            new { name = "Journey Course Updated", duration = 35, departmentId, instructorId });
        await CheckAsync(admin, HttpMethod.Put, $"/api/course-sessions/{sessionId}", 204,
            new { title = "Journey Session Updated", date = "2026-12-19", courseId, instructorId });
        await CheckAsync(admin, HttpMethod.Delete, $"/api/attendance/{ownAttendanceId}", 204);
        foreach (var role in new[] { admin, instructor, student })
        {
            var updatedCourse = await CheckAsync(role, HttpMethod.Get, $"/api/courses/{courseId}", 200);
            Assert.Equal("Journey Course Updated", updatedCourse.GetProperty("name").GetString());
            var updatedSession = await CheckAsync(role, HttpMethod.Get, $"/api/course-sessions/{sessionId}", 200);
            Assert.Equal("Journey Session Updated", updatedSession.GetProperty("title").GetString());
            await CheckAsync(role, HttpMethod.Get, $"/api/attendance/{ownAttendanceId}", 404);
        }
        var emptyOwnAttendance = await CheckAsync(student, HttpMethod.Get, $"/api/attendance?courseSessionId={sessionId}", 200);
        Assert.Equal(0, emptyOwnAttendance.GetProperty("totalCount").GetInt32());
        var instructorAttendance = await CheckAsync(instructor, HttpMethod.Get, $"/api/attendance?courseSessionId={sessionId}", 200);
        Assert.Equal(otherAttendanceId, Assert.Single(instructorAttendance.GetProperty("items").EnumerateArray()).GetProperty("id").GetInt32());
        output.WriteLine("Deleted only the first mark; Instructor still saw the control student's mark.");

        await CheckAsync(student, HttpMethod.Post, "/api/attendance", 403, new { courseSessionId = sessionId, studentId, grade = 100 });
        await CheckAsync(instructor, HttpMethod.Put, $"/api/students/{studentId}", 403,
            new { firstName = "Forbidden", lastName = "Change" });
        // Remove enrollments so the course deletion reaches the session-specific guard.
        await CheckAsync(admin, HttpMethod.Delete, $"/api/courses/{courseId}/students/{studentId}", 204);
        await CheckAsync(admin, HttpMethod.Delete, $"/api/courses/{courseId}/students/{peerId}", 204);
        var conflict = await CheckAsync(admin, HttpMethod.Delete, $"/api/courses/{courseId}", 409);
        Assert.Equal("Cannot delete course with existing sessions", conflict.GetProperty("detail").GetString());
        await CheckAsync(admin, HttpMethod.Get, $"/api/courses/{courseId}", 200);
        await CheckAsync(admin, HttpMethod.Get, $"/api/course-sessions/{sessionId}", 200);
    }
}
