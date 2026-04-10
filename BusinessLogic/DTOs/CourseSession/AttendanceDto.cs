namespace BusinessLogic.DTOs.CourseSession;

public class AttendanceDto
{
    public int Id { get; set; }
    public int CourseSessionId { get; set; }
    public string SessionTitle { get; set; } = string.Empty;
    public int StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int? Grade { get; set; }
    public string? Notes { get; set; }
}
