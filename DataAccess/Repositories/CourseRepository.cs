using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class CourseRepository : GenericRepository<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Course?> GetCourseWithDetailsAsync(int courseId)
    {
        return await _dbSet
            .Include(c => c.Department)
            .Include(c => c.Instructor)
            .Include(c => c.CourseStudents)
                .ThenInclude(cs => cs.Student)
            .FirstOrDefaultAsync(c => c.Id == courseId);
    }

    public async Task<List<Course>> GetCoursesByDepartmentAsync(int departmentId)
    {
        return await _dbSet
            .Include(c => c.Department)
            .Include(c => c.Instructor)
            .Where(c => c.DepartmentId == departmentId)
            .ToListAsync();
    }

    public async Task<List<Course>> GetCoursesByInstructorAsync(int instructorId)
    {
        return await _dbSet
            .Include(c => c.Department)
            .Include(c => c.Instructor)
            .Where(c => c.InstructorId == instructorId)
            .ToListAsync();
    }

    public async Task<List<Course>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(c => c.Department)
            .Include(c => c.Instructor)
            .ToListAsync();
    }
}
