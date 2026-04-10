namespace BusinessLogic.DTOs.CourseSession;

public class CourseSessionUpdateDto
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int InstructorId { get; set; }
    public DateTime Date { get; set; }
    public string Title { get; set; } = string.Empty;
}
