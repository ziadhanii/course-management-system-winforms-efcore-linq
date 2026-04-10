using DataAccess.Entities;

namespace DataAccess.Interfaces;

public interface IInstructorRepository : IGenericRepository<Instructor>
{
    Task<Instructor?> GetInstructorWithCoursesAsync(int instructorId);
    Task<List<Instructor>> GetInstructorsByDepartmentAsync(int departmentId);
    Task<List<Instructor>> GetAllWithDepartmentAsync();
}
