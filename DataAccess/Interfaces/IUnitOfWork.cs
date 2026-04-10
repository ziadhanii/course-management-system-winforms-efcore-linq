namespace DataAccess.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IStudentRepository Students { get; }
    ICourseRepository Courses { get; }
    IInstructorRepository Instructors { get; }
    IDepartmentRepository Departments { get; }
    ICourseStudentRepository CourseStudents { get; }
    ICourseSessionRepository CourseSessions { get; }
    ICourseSessionAttendanceRepository CourseSessionAttendances { get; }

    Task<int> SaveChangesAsync();
}
