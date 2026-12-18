using DataAccess.Interfaces;

namespace DataAccess.Entities;

public class Student : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;

    // Navigation
    public ICollection<CourseStudent> CourseStudents { get; set; } = new List<CourseStudent>();
    public ICollection<CourseSessionAttendance> CourseSessionAttendances { get; set; } = new List<CourseSessionAttendance>();
}
