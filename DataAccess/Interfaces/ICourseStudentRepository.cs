using DataAccess.Entities;

namespace DataAccess.Interfaces;

public interface ICourseStudentRepository : IGenericRepository<CourseStudent>
{
    Task<CourseStudent?> GetEnrollmentAsync(int courseId, int studentId);
    Task<CourseStudent?> GetDeletedEnrollmentAsync(int courseId, int studentId);
    Task<bool> IsStudentEnrolledAsync(int courseId, int studentId);
}
