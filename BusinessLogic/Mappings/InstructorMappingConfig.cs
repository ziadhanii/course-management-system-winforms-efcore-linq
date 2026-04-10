using BusinessLogic.DTOs.Instructor;
using DataAccess.Entities;
using Mapster;

namespace BusinessLogic.Mappings;

public class InstructorMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {

        config.NewConfig<Instructor, InstructorDto>()
            .Map(dest => dest.DepartmentName, src => src.Department != null ? src.Department.Name : string.Empty);


        config.NewConfig<InstructorCreateDto, Instructor>()
            .Map(dest => dest.FirstName, src => src.FirstName.Trim())
            .Map(dest => dest.LastName, src => src.LastName.Trim())
            .Map(dest => dest.Phone, src => src.Phone != null ? src.Phone.Trim() : string.Empty);


        config.NewConfig<InstructorUpdateDto, Instructor>()
            .Map(dest => dest.FirstName, src => src.FirstName.Trim())
            .Map(dest => dest.LastName, src => src.LastName.Trim())
            .Map(dest => dest.Phone, src => src.Phone != null ? src.Phone.Trim() : string.Empty)
            .Ignore(dest => dest.Department)
            .Ignore(dest => dest.Courses)
            .Ignore(dest => dest.CourseSessions);
    }
}
