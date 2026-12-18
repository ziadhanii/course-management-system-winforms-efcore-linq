using API.Auth;
using Xunit;

namespace API.Tests;

public sealed partial class CrudTests
{
    [Fact]
    public async Task ProfilesAndCourseAssignmentsStayWithinTheSignedInUsersScope()
    {
        using var app = new TestApplication();
        app.UseKestrel(0);
        using var admin = app.CreateClient();
        using var instructorA = app.CreateClient();
        using var instructorB = app.CreateClient();
        using var studentA = app.CreateClient();
        using var studentB = app.CreateClient();
        await app.CreateDatabaseAsync();
        await app.CreateUserAsync("profile-admin@example.test", Roles.Admin);
        await app.CreateUserAsync("profile-instructor-a@example.test", Roles.Instructor, 1);
        await app.CreateUserAsync("profile-instructor-b@example.test", Roles.Instructor, 3);
        await app.CreateUserAsync("profile-student-a@example.test", Roles.Student);
        await app.CreateUserAsync("profile-student-b@example.test", Roles.Student);
        await app.LinkStudentAsync("profile-student-a@example.test", 1);
        await app.LinkStudentAsync("profile-student-b@example.test", 2);
        await SignInAsync(admin, "profile-admin@example.test");
        await SignInAsync(instructorA, "profile-instructor-a@example.test");
        await SignInAsync(instructorB, "profile-instructor-b@example.test");
        var studentTokens = await SignInAsync(studentA, "profile-student-a@example.test");
        await SignInAsync(studentB, "profile-student-b@example.test");

        var roles = new[] { (admin, "Admin"), (instructorA, "Instructor"), (studentA, "Student") };
        var ids = new List<string>();
        foreach (var (client, role) in roles)
        {
            var before = await CheckAsync(client, HttpMethod.Get, "/api/profile/me", 200);
            var id = before.GetProperty("account").GetProperty("id").GetString()!;
            ids.Add(id);
            await CheckAsync(client, HttpMethod.Put, "/api/profile/me", 204,
                new { firstName = role, lastName = "Updated", phone = "+201234567890", contactEmail = "private@example.test", role = "Admin", studentId = 99, instructorId = 99 });
            var after = await CheckAsync(client, HttpMethod.Get, "/api/profile/me", 200);
            Assert.Equal(role, after.GetProperty("account").GetProperty("firstName").GetString());
            Assert.Equal(role, after.GetProperty("account").GetProperty("roles")[0].GetString());
            Assert.Equal("+201234567890", after.GetProperty("account").GetProperty("phone").GetString());
            Assert.Equal(before.GetProperty("student").GetRawText(), after.GetProperty("student").GetRawText());
            Assert.Equal(before.GetProperty("instructor").GetRawText(), after.GetProperty("instructor").GetRawText());
        }
        for (var i = 0; i < roles.Length; i++)
        {
            await CheckAsync(roles[i].Item1, HttpMethod.Put, $"/api/profile/{ids[(i + 1) % roles.Length]}", 405, new { firstName = "Blocked", lastName = "Edit" });
        }
        await CheckAsync(admin, HttpMethod.Get, $"/api/profile/{ids[2]}", 200);
        await CheckAsync(instructorA, HttpMethod.Get, $"/api/profile/{ids[2]}", 403);
        await CheckAsync(studentB, HttpMethod.Get, $"/api/profile/{ids[2]}", 403);
        var rosterProfile = await CheckAsync(instructorA, HttpMethod.Get, "/api/profile/students/1", 200);
        Assert.Null(rosterProfile.GetProperty("account").GetProperty("contactEmail").GetString());
        Assert.Null(rosterProfile.GetProperty("student").GetProperty("phone").GetString());
        await CheckAsync(instructorB, HttpMethod.Get, "/api/profile/students/1", 404);

        var sessionA = await CheckAsync(instructorA, HttpMethod.Get, "/api/course-sessions/1", 200);
        var sessionB = await CheckAsync(instructorB, HttpMethod.Get, "/api/course-sessions/10", 200);
        Assert.Equal(1, sessionA.GetProperty("instructorId").GetInt32());
        Assert.Equal(3, sessionB.GetProperty("instructorId").GetInt32());
        var rosterA = await CheckAsync(instructorA, HttpMethod.Get, "/api/courses/1/students", 200);
        Assert.Contains(rosterA.GetProperty("items").EnumerateArray(), x => x.GetProperty("id").GetInt32() == 1);
        var own = await CheckAsync(studentA, HttpMethod.Get, "/api/attendance/1", 200);
        var peer = await CheckAsync(studentB, HttpMethod.Get, "/api/attendance/2", 200);
        Assert.Equal(1, own.GetProperty("studentId").GetInt32());
        Assert.Equal(2, peer.GetProperty("studentId").GetInt32());
        Assert.Equal(1, own.GetProperty("courseSessionId").GetInt32());
        Assert.Equal(1, peer.GetProperty("courseSessionId").GetInt32());
        await CheckAsync(instructorA, HttpMethod.Get, "/api/course-sessions/10", 404);
        await CheckAsync(instructorA, HttpMethod.Put, "/api/course-sessions/10", 404,
            new { courseId = 5, instructorId = 1, title = "Blocked", date = "2026-12-18" });
        await CheckAsync(instructorA, HttpMethod.Delete, "/api/course-sessions/10", 404);
        await CheckAsync(instructorA, HttpMethod.Post, "/api/attendance", 404, new { courseSessionId = 10, studentId = 1 });
        await CheckAsync(instructorA, HttpMethod.Post, "/api/attendance", 400, new { courseSessionId = 1, studentId = 10 });
        await CheckAsync(studentA, HttpMethod.Get, "/api/attendance/2", 404);
        await CheckAsync(studentA, HttpMethod.Put, "/api/attendance/2", 403, new { grade = 100 });
        await CheckAsync(studentA, HttpMethod.Delete, "/api/attendance/2", 403);
        await CheckAsync(studentB, HttpMethod.Get, "/api/attendance/1", 404);

        var newPassword = TestPassword + "Updated!9";
        await CheckAsync(studentA, HttpMethod.Put, "/api/profile/me/password", 400,
            new { currentPassword = "Wrong-test-password!9", newPassword });
        await CheckAsync(studentA, HttpMethod.Put, "/api/profile/me/password", 204, new { currentPassword = TestPassword, newPassword });
        await CheckAsync(studentA, HttpMethod.Get, "/api/profile/me", 401);
        await CheckAsync(studentA, HttpMethod.Post, "/api/auth/refresh", 401, new { refreshToken = studentTokens.RefreshToken });
        await CheckAsync(studentA, HttpMethod.Post, "/api/auth/login", 401, new { email = "profile-student-a@example.test", password = TestPassword });
        await CheckAsync(studentA, HttpMethod.Post, "/api/auth/login", 200, new { email = "profile-student-a@example.test", password = newPassword });
    }
}
