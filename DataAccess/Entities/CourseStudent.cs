namespace DataAccess.Entities;

public class CourseStudent
{
    public int CourseId { get; set; }
    public int StudentId { get; set; }

    // Navigation
    public Course Course { get; set; } = null!;
    public Student Student { get; set; } = null!;
}
