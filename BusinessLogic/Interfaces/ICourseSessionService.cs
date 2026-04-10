using BusinessLogic.DTOs;
using BusinessLogic.DTOs.CourseSession;

namespace BusinessLogic.Interfaces;

public interface ICourseSessionService
{
    Task<Result<List<CourseSessionDto>>> GetAllSessionsAsync();
    Task<Result<List<CourseSessionDto>>> GetSessionsByCourseAsync(int courseId);
    Task<Result<CourseSessionDto>> GetSessionByIdAsync(int id);
    Task<Result<CourseSessionDto>> CreateSessionAsync(CourseSessionCreateDto dto);
    Task<Result<CourseSessionDto>> UpdateSessionAsync(CourseSessionUpdateDto dto);
    Task<Result> DeleteSessionAsync(int id);

    // attendance methods
    Task<Result<List<AttendanceDto>>> GetSessionAttendanceAsync(int sessionId);
    Task<Result<AttendanceDto>> AddAttendanceAsync(AttendanceCreateDto dto);
    Task<Result<AttendanceDto>> UpdateAttendanceAsync(AttendanceUpdateDto dto);
    Task<Result> DeleteAttendanceAsync(int id);
}
