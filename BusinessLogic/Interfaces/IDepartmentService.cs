using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Department;

namespace BusinessLogic.Interfaces;

public interface IDepartmentService
{
    Task<Result<List<DepartmentDto>>> GetAllDepartmentsAsync();
    Task<Result<DepartmentDto>> GetDepartmentByIdAsync(int id);
    Task<Result<DepartmentDto>> CreateDepartmentAsync(DepartmentCreateDto dto);
    Task<Result<DepartmentDto>> UpdateDepartmentAsync(DepartmentUpdateDto dto);
    Task<Result> DeleteDepartmentAsync(int id);
}
