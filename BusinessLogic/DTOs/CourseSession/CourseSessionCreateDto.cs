namespace BusinessLogic.DTOs.CourseSession;

public class CourseSessionCreateDto
{
    public int CourseId { get; set; }
    public int InstructorId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = string.Empty;
}
