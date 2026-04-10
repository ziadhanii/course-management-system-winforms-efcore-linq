using BusinessLogic.DTOs.Course;
using DataAccess.Entities;
using Mapster;

namespace BusinessLogic.Mappings;

public class CourseMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {

        config.NewConfig<Course, CourseDto>()
            .Map(dest => dest.DepartmentName, src => src.Department != null ? src.Department.Name : string.Empty)
            .Map(dest => dest.InstructorName, src => src.Instructor != null
                ? $"{src.Instructor.FirstName} {src.Instructor.LastName}"
                : string.Empty);


        config.NewConfig<CourseCreateDto, Course>()
            .Map(dest => dest.Name, src => src.Name.Trim());


        config.NewConfig<CourseUpdateDto, Course>()
            .Map(dest => dest.Name, src => src.Name.Trim())
            .Ignore(dest => dest.Department)
            .Ignore(dest => dest.Instructor)
            .Ignore(dest => dest.CourseStudents)
            .Ignore(dest => dest.CourseSessions);
    }
}
