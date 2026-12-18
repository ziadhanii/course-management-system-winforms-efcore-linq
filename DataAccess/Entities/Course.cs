using DataAccess.Interfaces;

namespace DataAccess.Entities;

public class Course : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Duration { get; set; }
    public int DepartmentId { get; set; }
    public int InstructorId { get; set; }

    // Navigation
    public Department Department { get; set; } = null!;
    public Instructor Instructor { get; set; } = null!;
    public ICollection<CourseStudent> CourseStudents { get; set; } = new List<CourseStudent>();
    public ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();
}
