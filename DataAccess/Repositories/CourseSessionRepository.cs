using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class CourseSessionRepository : GenericRepository<CourseSession>, ICourseSessionRepository
{
    public CourseSessionRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<CourseSession?> GetSessionWithAttendanceAsync(int sessionId)
    {
        return await _dbSet
            .Include(cs => cs.Course)
            .Include(cs => cs.Instructor)
            .Include(cs => cs.CourseSessionAttendances)
                .ThenInclude(csa => csa.Student)
            .FirstOrDefaultAsync(cs => cs.Id == sessionId);
    }

    public async Task<CourseSession?> GetSessionWithDetailsAsync(int sessionId)
    {
        return await _dbSet
            .Include(cs => cs.Course)
            .Include(cs => cs.Instructor)
            .Include(cs => cs.CourseSessionAttendances)
            .FirstOrDefaultAsync(cs => cs.Id == sessionId);
    }

    public async Task<List<CourseSession>> GetSessionsByCourseAsync(int courseId)
    {
        return await _dbSet
            .Include(cs => cs.Course)
            .Include(cs => cs.Instructor)
            .Include(cs => cs.CourseSessionAttendances)
            .Where(cs => cs.CourseId == courseId)
            .OrderByDescending(cs => cs.Date)
            .ToListAsync();
    }

    public async Task<List<CourseSession>> GetAllWithDetailsAsync()
    {
        return await _dbSet
            .Include(cs => cs.Course)
            .Include(cs => cs.Instructor)
            .Include(cs => cs.CourseSessionAttendances)
            .OrderByDescending(cs => cs.Date)
            .ToListAsync();
    }
}
