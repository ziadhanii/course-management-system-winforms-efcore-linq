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

    public Task<PageResponse<CourseSessionDto>> GetCourseSessionsAsync(PageRequest page, int? courseId,
        CancellationToken cancellationToken)
    {
        var query = unitOfWork.CourseSessions.Query().AsNoTracking();
        if (courseId is int id)
            query = query.Where(x => x.CourseId == id);

        return ReadPageAsync(query.OrderBy(x => x.Id).Select(x => new CourseSessionDto
        {
            Id = x.Id,
            CourseId = x.CourseId,
            CourseName = x.Course.Name,
            InstructorId = x.InstructorId,
            InstructorName = x.Instructor.FirstName + " " + x.Instructor.LastName,
            Date = x.Date,
            Title = x.Title,
            AttendanceCount = x.CourseSessionAttendances.Count
        }), page, cancellationToken);
    }

    public Task<PageResponse<AttendanceDto>> GetAttendanceAsync(PageRequest page, int? courseSessionId,
        CancellationToken cancellationToken)
    {
        var query = unitOfWork.CourseSessionAttendances.Query().AsNoTracking();
        if (courseSessionId is int id)
            query = query.Where(x => x.CourseSessionId == id);

        return ReadPageAsync(query.OrderBy(x => x.Id).Select(AttendanceProjection), page, cancellationToken);
    }

    public async Task<Result<AttendanceDto>> GetAttendanceByIdAsync(int id, CancellationToken cancellationToken)
    {
        var item = await unitOfWork.CourseSessionAttendances.Query().AsNoTracking()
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

    private static async Task<PageResponse<T>> ReadPageAsync<T>(IQueryable<T> query, PageRequest page,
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
