using BusinessLogic.DTOs.Course;

namespace BusinessLogic.DTOs.Student;

public class StudentWithCoursesDto : StudentDto
{
    public List<StudentCoursesDto> Courses { get; set; } = new();
}
