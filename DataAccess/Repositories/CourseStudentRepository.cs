using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class CourseStudentRepository : GenericRepository<CourseStudent>, ICourseStudentRepository
{
    public CourseStudentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<CourseStudent?> GetEnrollmentAsync(int courseId, int studentId)
    {
        return await _dbSet
            .Include(cs => cs.Course)
            .Include(cs => cs.Student)
            .FirstOrDefaultAsync(cs => cs.CourseId == courseId && cs.StudentId == studentId);
    }

    public Task<CourseStudent?> GetDeletedEnrollmentAsync(int courseId, int studentId) =>
        _dbSet.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.IsDeleted && x.CourseId == courseId && x.StudentId == studentId);

    public async Task<bool> IsStudentEnrolledAsync(int courseId, int studentId)
    {
        return await _dbSet.AnyAsync(cs => cs.CourseId == courseId && cs.StudentId == studentId);
    }
}
