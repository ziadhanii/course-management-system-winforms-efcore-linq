using BusinessLogic.DTOs.Course;
using BusinessLogic.DTOs.Student;
using DataAccess.Entities;
using Mapster;

namespace BusinessLogic.Mappings;

public class StudentMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {

        config.NewConfig<Student, StudentDto>();


        config.NewConfig<StudentCreateDto, Student>()
            .Map(dest => dest.FirstName, src => src.FirstName.Trim())
            .Map(dest => dest.LastName, src => src.LastName.Trim())
            .Map(dest => dest.Phone, src => src.Phone != null ? src.Phone.Trim() : string.Empty);


        config.NewConfig<StudentUpdateDto, Student>()
            .Map(dest => dest.FirstName, src => src.FirstName.Trim())
            .Map(dest => dest.LastName, src => src.LastName.Trim())
            .Map(dest => dest.Phone, src => src.Phone != null ? src.Phone.Trim() : string.Empty)
            .Ignore(dest => dest.CourseStudents)
            .Ignore(dest => dest.CourseSessionAttendances);
    }
}
