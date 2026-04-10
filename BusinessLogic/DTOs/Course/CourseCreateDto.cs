namespace BusinessLogic.DTOs.Course;

public class CourseCreateDto
{
    public string Name { get; set; } = string.Empty;
    public int Duration { get; set; }
    public int DepartmentId { get; set; }
    public int InstructorId { get; set; }
}
