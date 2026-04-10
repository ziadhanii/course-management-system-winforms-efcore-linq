namespace BusinessLogic.DTOs.CourseSession;

public class AttendanceCreateDto
{
    public int CourseSessionId { get; set; }
    public int StudentId { get; set; }
    public int? Grade { get; set; }
    public string? Notes { get; set; }
}
