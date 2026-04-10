using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Student?> GetStudentWithCoursesAsync(int studentId)
    {
        return await _dbSet
            .Include(s => s.CourseStudents)
                .ThenInclude(cs => cs.Course)
                    .ThenInclude(c => c.Department)
            .Include(s => s.CourseStudents)
                .ThenInclude(cs => cs.Course)
                    .ThenInclude(c => c.Instructor)
            .FirstOrDefaultAsync(s => s.Id == studentId);
    }

    public async Task<IEnumerable<Student>> GetStudentsByCourseAsync(int courseId)
    {
        return await _dbSet
            .Where(s => s.CourseStudents.Any(cs => cs.CourseId == courseId))
            .ToListAsync();
    }

    public async Task<IEnumerable<Student>> SearchStudentsAsync(string searchTerm)
    {
        var term = searchTerm.ToLower();
        return await _dbSet
            .Where(s => s.FirstName.ToLower().Contains(term) ||
                       s.LastName.ToLower().Contains(term) ||
                       s.Phone.Contains(term))
            .ToListAsync();
    }
}
