using BusinessLogic.DTOs.Department;
using DataAccess.Entities;
using Mapster;

namespace BusinessLogic.Mappings;

public class DepartmentMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {

        config.NewConfig<Department, DepartmentDto>()
            .Map(dest => dest.ManagerName, src => src.Manager != null
                ? $"{src.Manager.FirstName} {src.Manager.LastName}"
                : null);


        config.NewConfig<DepartmentCreateDto, Department>()
            .Map(dest => dest.Name, src => src.Name.Trim())
            .Map(dest => dest.Location, src => (src.Location ?? string.Empty).Trim());


        config.NewConfig<DepartmentUpdateDto, Department>()
            .Map(dest => dest.Name, src => src.Name.Trim())
            .Map(dest => dest.Location, src => (src.Location ?? string.Empty).Trim())
            .Ignore(dest => dest.Manager)
            .Ignore(dest => dest.Instructors)
            .Ignore(dest => dest.Courses);
    }
}

