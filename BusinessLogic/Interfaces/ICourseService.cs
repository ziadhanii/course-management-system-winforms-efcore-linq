using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Course;

namespace BusinessLogic.Interfaces;

public interface ICourseService
{
    Task<Result<List<CourseDto>>> GetAllCoursesAsync();
    Task<Result<CourseDto>> GetCourseByIdAsync(int id);
    Task<Result<List<CourseDto>>> GetCoursesByDepartmentAsync(int departmentId);
    Task<Result<List<CourseDto>>> GetCoursesByInstructorAsync(int instructorId);
    Task<Result<CourseDto>> CreateCourseAsync(CourseCreateDto dto);
    Task<Result<CourseDto>> UpdateCourseAsync(CourseUpdateDto dto);
    Task<Result> DeleteCourseAsync(int id);
}
