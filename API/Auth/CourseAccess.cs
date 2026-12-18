using System.Data;
using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Auth;

public sealed class CourseAccess(IHttpContextAccessor context, UserManager<AppUser> users, IUnitOfWork unitOfWork,
    AppDbContext database)
{
    public bool IsAdmin => context.HttpContext!.User.IsInRole(Roles.Admin);

    public int? InstructorId => context.HttpContext!.User.IsInRole(Roles.Instructor) && int.TryParse(context.HttpContext!.User.FindFirst(JwtSettings.InstructorClaim)?.Value,
        out var id) && id > 0 ? id : null;

    public async Task<int?> GetStudentIdAsync()
    {
        var identity = context.HttpContext!.User;
        return identity.IsInRole(Roles.Student) ? (await users.GetUserAsync(identity))?.StudentId : null;
    }

    public async Task<IQueryable<CourseSession>> SessionsAsync()
    {
        var query = unitOfWork.CourseSessions.Query();
        if (IsAdmin)
            return query;
        if (InstructorId is int instructorId)
            return query.Where(x => x.InstructorId == instructorId);
        var studentId = await GetStudentIdAsync();
        return studentId is int id
            ? query.Where(x => x.Course.CourseStudents.Any(link => link.StudentId == id))
            : query.Where(x => false);
    }

    public async Task<IQueryable<CourseSessionAttendance>> AttendanceAsync()
    {
        var query = unitOfWork.CourseSessionAttendances.Query();
        if (IsAdmin)
            return query;
        if (InstructorId is int instructorId)
            return query.Where(x => x.CourseSession.InstructorId == instructorId);
        var studentId = await GetStudentIdAsync();
        return studentId is int id ? query.Where(x => x.StudentId == id) : query.Where(x => false);
    }

    public Task<bool> CanManageCourseAsync(int courseId) => IsAdmin ? Task.FromResult(true)
        : unitOfWork.Courses.AnyAsync(x => x.Id == courseId && x.InstructorId == InstructorId);

    public Task<bool> CanManageSessionAsync(int sessionId) => IsAdmin ? Task.FromResult(true)
        : unitOfWork.CourseSessions.AnyAsync(x => x.Id == sessionId && x.InstructorId == InstructorId);

    public Task<bool> CanManageAttendanceAsync(int id) => IsAdmin ? Task.FromResult(true)
        : unitOfWork.CourseSessionAttendances.AnyAsync(x => x.Id == id && x.CourseSession.InstructorId == InstructorId);

    public Task<bool> IsEnrolledForSessionAsync(int sessionId, int studentId) =>
        unitOfWork.CourseSessions.AnyAsync(x => x.Id == sessionId && x.Course.CourseStudents.Any(link => link.StudentId == studentId));

    // Keep the ownership check and shared write in one transaction so reassignment cannot race the write.
    public async Task<T> WriteAsync<T>(Func<Task<T>> action, CancellationToken cancellationToken)
    {
        await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var result = await action();
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
