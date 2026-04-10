using DataAccess.Entities;

namespace DataAccess.Interfaces;

public interface IStudentRepository : IGenericRepository<Student>
{
    Task<Student?> GetStudentWithCoursesAsync(int studentId);
    Task<IEnumerable<Student>> GetStudentsByCourseAsync(int courseId);
    Task<IEnumerable<Student>> SearchStudentsAsync(string searchTerm);
}
