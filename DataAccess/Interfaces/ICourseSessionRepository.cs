using DataAccess.Entities;

namespace DataAccess.Interfaces;

public interface ICourseSessionRepository : IGenericRepository<CourseSession>
{
    Task<CourseSession?> GetSessionWithAttendanceAsync(int sessionId);
    Task<CourseSession?> GetSessionWithDetailsAsync(int sessionId);
    Task<List<CourseSession>> GetSessionsByCourseAsync(int courseId);
    Task<List<CourseSession>> GetAllWithDetailsAsync();
}
