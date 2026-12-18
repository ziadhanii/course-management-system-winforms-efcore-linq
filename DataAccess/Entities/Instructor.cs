using DataAccess.Interfaces;

namespace DataAccess.Entities;

public class Instructor : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public int DepartmentId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    // Navigation
    public Department Department { get; set; } = null!;
    public ICollection<Course> Courses { get; set; } = new List<Course>();
    public ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();
}
