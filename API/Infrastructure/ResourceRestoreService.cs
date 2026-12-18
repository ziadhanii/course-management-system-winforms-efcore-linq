using System.Data;
using System.Linq.Expressions;
using BusinessLogic.DTOs;
using DataAccess.Context;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure;

public sealed class ResourceRestoreService(IUnitOfWork unitOfWork, AppDbContext database)
{
    public Task<Result> RestoreCourseAsync(int id, CancellationToken cancellationToken) => RestoreAsync(
        unitOfWork.Courses.Query(), x => x.Id == id, async x =>
            await unitOfWork.Departments.AnyAsync(d => d.Id == x.DepartmentId) &&
            await unitOfWork.Instructors.AnyAsync(i => i.Id == x.InstructorId), cancellationToken);

    public Task<Result> RestoreDepartmentAsync(int id, CancellationToken cancellationToken) => RestoreAsync(
        unitOfWork.Departments.Query(), x => x.Id == id, async x =>
            x.ManagerId is null || await unitOfWork.Instructors.AnyAsync(i => i.Id == x.ManagerId), cancellationToken);

    public Task<Result> RestoreInstructorAsync(int id, CancellationToken cancellationToken) => RestoreAsync(
        unitOfWork.Instructors.Query(), x => x.Id == id,
        x => unitOfWork.Departments.AnyAsync(d => d.Id == x.DepartmentId), cancellationToken);

    public Task<Result> RestoreStudentAsync(int id, CancellationToken cancellationToken) => RestoreAsync(
        unitOfWork.Students.Query(), x => x.Id == id, _ => Task.FromResult(true), cancellationToken);

    public Task<Result> RestoreSessionAsync(int id, CancellationToken cancellationToken) => RestoreAsync(
        unitOfWork.CourseSessions.Query(), x => x.Id == id, async x =>
            await unitOfWork.Courses.AnyAsync(c => c.Id == x.CourseId) &&
            await unitOfWork.Instructors.AnyAsync(i => i.Id == x.InstructorId), cancellationToken);

    public Task<Result> RestoreAttendanceAsync(int id, CancellationToken cancellationToken) => RestoreAsync(
        unitOfWork.CourseSessionAttendances.Query(), x => x.Id == id, async x =>
            await unitOfWork.CourseSessions.AnyAsync(s => s.Id == x.CourseSessionId) &&
            await unitOfWork.Students.AnyAsync(s => s.Id == x.StudentId) &&
            !await unitOfWork.CourseSessionAttendances.AnyAsync(a =>
                a.CourseSessionId == x.CourseSessionId && a.StudentId == x.StudentId), cancellationToken);

    private async Task<Result> RestoreAsync<T>(IQueryable<T> query, Expression<Func<T, bool>> predicate,
        Func<T, Task<bool>> canRestore, CancellationToken cancellationToken) where T : class, ISoftDeletable
    {
        await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var entity = await query.IgnoreQueryFilters().SingleOrDefaultAsync(predicate, cancellationToken);
        if (entity is null)
            return Result.FailureResult("Record not found");
        if (!entity.IsDeleted)
            return Result.SuccessResult();
        if (!await canRestore(entity))
            return Result.FailureResult("Cannot restore while a required record is deleted or an active record already exists");

        entity.IsDeleted = false;
        await unitOfWork.SaveChangesAsync();
        await transaction.CommitAsync(cancellationToken);
        return Result.SuccessResult();
    }
}
