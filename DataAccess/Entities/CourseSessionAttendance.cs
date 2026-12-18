using DataAccess.Interfaces;

namespace DataAccess.Entities;

public class CourseSessionAttendance : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int Id { get; set; }
    public int CourseSessionId { get; set; }
    public int StudentId { get; set; }
    public int? Grade { get; set; }
    public string? Notes { get; set; }

    // Navigation
    public CourseSession CourseSession { get; set; } = null!;
    public Student Student { get; set; } = null!;
}
