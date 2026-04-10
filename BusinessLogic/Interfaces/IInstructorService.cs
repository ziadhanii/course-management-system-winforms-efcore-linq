using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Instructor;

namespace BusinessLogic.Interfaces;

public interface IInstructorService
{
    Task<Result<List<InstructorDto>>> GetAllInstructorsAsync();
    Task<Result<InstructorDto>> GetInstructorByIdAsync(int id);
    Task<Result<List<InstructorDto>>> GetInstructorsByDepartmentAsync(int departmentId);
    Task<Result<InstructorDto>> CreateInstructorAsync(InstructorCreateDto dto);
    Task<Result<InstructorDto>> UpdateInstructorAsync(InstructorUpdateDto dto);
    Task<Result> DeleteInstructorAsync(int id);
}
