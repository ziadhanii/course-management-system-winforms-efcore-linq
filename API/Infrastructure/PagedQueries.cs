using System.Linq.Expressions;
using API.Contracts;
using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Course;
using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.DTOs.Department;
using BusinessLogic.DTOs.Instructor;
using BusinessLogic.DTOs.Student;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure;

public sealed class PagedQueries(IUnitOfWork unitOfWork, TypeAdapterConfig mapster)
{
    public Task<PageResponse<CourseDto>> GetCoursesAsync(PageRequest page, CancellationToken cancellationToken) =>
        ReadPageAsync(unitOfWork.Courses.Query().AsNoTracking().OrderBy(x => x.Id).ProjectToType<CourseDto>(mapster),
            page, cancellationToken);

    public Task<PageResponse<DepartmentDto>> GetDepartmentsAsync(PageRequest page, CancellationToken cancellationToken) =>
        ReadPageAsync(unitOfWork.Departments.Query().AsNoTracking().OrderBy(x => x.Id).ProjectToType<DepartmentDto>(mapster),
            page, cancellationToken);

    public Task<PageResponse<InstructorDto>> GetInstructorsAsync(PageRequest page, CancellationToken cancellationToken) =>
        ReadPageAsync(unitOfWork.Instructors.Query().AsNoTracking().OrderBy(x => x.Id).ProjectToType<InstructorDto>(mapster),
            page, cancellationToken);

    public Task<PageResponse<StudentDto>> GetStudentsAsync(PageRequest page, CancellationToken cancellationToken) =>
        ReadPageAsync(unitOfWork.Students.Query().AsNoTracking().OrderBy(x => x.Id).ProjectToType<StudentDto>(mapster),
            page, cancellationToken);

    public Task<PageResponse<CourseSessionDto>> GetCourseSessionsAsync(IQueryable<CourseSession> source, PageRequest page, int? courseId,
        CancellationToken cancellationToken)
    {
        var query = source.AsNoTracking();
        if (courseId is int id)
            query = query.Where(x => x.CourseId == id);

        return ReadPageAsync(query.OrderBy(x => x.Id).Select(SessionProjection), page, cancellationToken);
    }

    public async Task<Result<CourseSessionDto>> GetSessionAsync(IQueryable<CourseSession> source, int id,
        CancellationToken cancellationToken)
    {
        var item = await source.AsNoTracking().Where(x => x.Id == id).Select(SessionProjection)
            .SingleOrDefaultAsync(cancellationToken);
        return item is null ? Result<CourseSessionDto>.FailureResult("Session not found")
            : Result<CourseSessionDto>.SuccessResult(item);
    }

    private static readonly Expression<Func<CourseSession, CourseSessionDto>> SessionProjection = x => new()
    {
        Id = x.Id,
        CourseId = x.CourseId,
        CourseName = x.Course.Name,
        InstructorId = x.InstructorId,
        InstructorName = x.Instructor.FirstName + " " + x.Instructor.LastName,
        Date = x.Date,
        Title = x.Title,
        AttendanceCount = x.CourseSessionAttendances.Count
    };

    public Task<PageResponse<AttendanceDto>> GetAttendanceAsync(IQueryable<CourseSessionAttendance> source, PageRequest page, int? courseSessionId,
        CancellationToken cancellationToken)
    {
        var query = source.AsNoTracking();
        if (courseSessionId is int id)
            query = query.Where(x => x.CourseSessionId == id);

        return ReadPageAsync(query.OrderBy(x => x.Id).Select(AttendanceProjection), page, cancellationToken);
    }

    public async Task<Result<AttendanceDto>> GetAttendanceByIdAsync(IQueryable<CourseSessionAttendance> source, int id, CancellationToken cancellationToken)
    {
        var item = await source.AsNoTracking()
            .Where(x => x.Id == id).Select(AttendanceProjection).SingleOrDefaultAsync(cancellationToken);

        return item is null
            ? Result<AttendanceDto>.FailureResult("Attendance record not found")
            : Result<AttendanceDto>.SuccessResult(item);
    }

    private static readonly Expression<Func<CourseSessionAttendance, AttendanceDto>> AttendanceProjection = x => new()
    {
        Id = x.Id,
        CourseSessionId = x.CourseSessionId,
        SessionTitle = x.CourseSession.Title,
        StudentId = x.StudentId,
        StudentName = x.Student.FirstName + " " + x.Student.LastName,
        Grade = x.Grade,
        Notes = x.Notes
    };

    internal static async Task<PageResponse<T>> ReadPageAsync<T>(IQueryable<T> query, PageRequest page,
        CancellationToken cancellationToken)
    {
        var total = await query.CountAsync(cancellationToken);
        var offset = ((long)page.Page - 1) * page.PageSize;
        IReadOnlyList<T> items = offset < total
            ? await query.Skip((int)offset).Take(page.PageSize).ToListAsync(cancellationToken)
            : [];

        return new(items, page.Page, page.PageSize, total);
    }
}
