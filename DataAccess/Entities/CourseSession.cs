using DataAccess.Interfaces;

namespace DataAccess.Entities;

public class CourseSession : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int InstructorId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = string.Empty;

    // Navigation
    public Course Course { get; set; } = null!;
    public Instructor Instructor { get; set; } = null!;
    public ICollection<CourseSessionAttendance> CourseSessionAttendances { get; set; } = new List<CourseSessionAttendance>();
}
