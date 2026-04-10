using DataAccess.Entities;

namespace DataAccess.Interfaces;

public interface ICourseSessionAttendanceRepository : IGenericRepository<CourseSessionAttendance>
{
    Task<List<CourseSessionAttendance>> GetAttendanceBySessionAsync(int sessionId);
    Task<List<CourseSessionAttendance>> GetAttendanceByStudentAsync(int studentId);
    Task<CourseSessionAttendance?> GetAttendanceWithDetailsAsync(int attendanceId);
}
