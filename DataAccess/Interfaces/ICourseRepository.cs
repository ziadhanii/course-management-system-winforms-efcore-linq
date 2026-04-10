using DataAccess.Entities;

namespace DataAccess.Interfaces;

public interface ICourseRepository : IGenericRepository<Course>
{
    Task<Course?> GetCourseWithDetailsAsync(int courseId);
    Task<List<Course>> GetCoursesByDepartmentAsync(int departmentId);
    Task<List<Course>> GetCoursesByInstructorAsync(int instructorId);
    Task<List<Course>> GetAllWithDetailsAsync();
}
