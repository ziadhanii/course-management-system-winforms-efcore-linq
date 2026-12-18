using DataAccess.Interfaces;

namespace DataAccess.Entities;

public class CourseStudent : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public int CourseId { get; set; }
    public int StudentId { get; set; }

    // Navigation
    public Course Course { get; set; } = null!;
    public Student Student { get; set; } = null!;
}
