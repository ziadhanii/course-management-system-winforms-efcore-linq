using DataAccess.Context;
using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories;

public class CourseSessionAttendanceRepository : GenericRepository<CourseSessionAttendance>, ICourseSessionAttendanceRepository
{
    public CourseSessionAttendanceRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<CourseSessionAttendance>> GetAttendanceBySessionAsync(int sessionId)
    {
        return await _dbSet
            .Include(csa => csa.CourseSession)
            .Include(csa => csa.Student)
            .Where(csa => csa.CourseSessionId == sessionId)
            .ToListAsync();
    }

    public async Task<List<CourseSessionAttendance>> GetAttendanceByStudentAsync(int studentId)
    {
        return await _dbSet
            .Include(csa => csa.CourseSession)
                .ThenInclude(cs => cs.Course)
            .Include(csa => csa.Student)
            .Where(csa => csa.StudentId == studentId)
            .OrderByDescending(csa => csa.CourseSession.Date)
            .ToListAsync();
    }

    public async Task<CourseSessionAttendance?> GetAttendanceWithDetailsAsync(int attendanceId)
    {
        return await _dbSet
            .Include(csa => csa.CourseSession)
            .Include(csa => csa.Student)
            .FirstOrDefaultAsync(csa => csa.Id == attendanceId);
    }
}
