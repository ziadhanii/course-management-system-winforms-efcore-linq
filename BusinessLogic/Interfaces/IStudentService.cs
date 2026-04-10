using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Student;

namespace BusinessLogic.Interfaces;

public interface IStudentService
{
    Task<Result<List<StudentDto>>> GetAllStudentsAsync();
    Task<Result<StudentDto>> GetStudentByIdAsync(int id);
    Task<Result<StudentWithCoursesDto>> GetStudentWithCoursesAsync(int id);
    Task<Result<List<StudentDto>>> SearchStudentsAsync(string searchTerm);
    Task<Result<List<StudentDto>>> GetStudentsByCourseAsync(int courseId);
    Task<Result<StudentDto>> CreateStudentAsync(StudentCreateDto dto);
    Task<Result<StudentDto>> UpdateStudentAsync(StudentUpdateDto dto);
    Task<Result> DeleteStudentAsync(int id);
    Task<Result> EnrollStudentInCourseAsync(int studentId, int courseId);
    Task<Result> UnenrollStudentFromCourseAsync(int studentId, int courseId);
}
