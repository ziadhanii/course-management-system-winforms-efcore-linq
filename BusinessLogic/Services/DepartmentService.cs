using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Department;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;
using FluentValidation;
using MapsterMapper;

namespace BusinessLogic.Services;

public class DepartmentService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IValidator<DepartmentCreateDto> createValidator,
    IValidator<DepartmentUpdateDto> updateValidator) : IDepartmentService
{
    public async Task<Result<List<DepartmentDto>>> GetAllDepartmentsAsync()
    {
        try
        {
            var departments = await unitOfWork.Departments.GetAllWithManagerAsync();
            var dtos = mapper.Map<List<DepartmentDto>>(departments);
            return Result<List<DepartmentDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<DepartmentDto>>.FailureResult($"Error retrieving departments: {ex.Message}");
        }
    }

    public async Task<Result<DepartmentDto>> GetDepartmentByIdAsync(int id)
    {
        try
        {
            var department = await unitOfWork.Departments.GetDepartmentWithDetailsAsync(id);
            if (department == null)
                return Result<DepartmentDto>.FailureResult("Department not found");

            return Result<DepartmentDto>.SuccessResult(mapper.Map<DepartmentDto>(department));
        }
        catch (Exception ex)
        {
            return Result<DepartmentDto>.FailureResult($"Error retrieving department: {ex.Message}");
        }
    }

    public async Task<Result<DepartmentDto>> CreateDepartmentAsync(DepartmentCreateDto dto)
    {
        try
        {
            var validationResult = await createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<DepartmentDto>.ValidationFailure(errors);
            }


            if (dto.ManagerId.HasValue)
            {
                var managerExists = await unitOfWork.Instructors.AnyAsync(i => i.Id == dto.ManagerId.Value);
                if (!managerExists)
                    return Result<DepartmentDto>.ValidationFailure(["Selected manager does not exist"]);
            }

            var department = mapper.Map<Department>(dto);

            await unitOfWork.Departments.AddAsync(department);
            await unitOfWork.SaveChangesAsync();

            var created = await unitOfWork.Departments.GetDepartmentWithDetailsAsync(department.Id);
            return Result<DepartmentDto>.SuccessResult(mapper.Map<DepartmentDto>(created!));
        }
        catch (Exception ex)
        {
            return Result<DepartmentDto>.FailureResult($"Error creating department: {ex.Message}");
        }
    }

    public async Task<Result<DepartmentDto>> UpdateDepartmentAsync(DepartmentUpdateDto dto)
    {
        try
        {
            var department = await unitOfWork.Departments.GetByIdAsync(dto.Id);
            if (department == null)
                return Result<DepartmentDto>.FailureResult("Department not found");

            var validationResult = await updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<DepartmentDto>.ValidationFailure(errors);
            }


            if (dto.ManagerId.HasValue)
            {
                var managerExists = await unitOfWork.Instructors.AnyAsync(i => i.Id == dto.ManagerId.Value);
                if (!managerExists)
                    return Result<DepartmentDto>.ValidationFailure(["Selected manager does not exist"]);
            }

            mapper.Map(dto, department);

            unitOfWork.Departments.Update(department);
            await unitOfWork.SaveChangesAsync();

            var updated = await unitOfWork.Departments.GetDepartmentWithDetailsAsync(department.Id);
            return Result<DepartmentDto>.SuccessResult(mapper.Map<DepartmentDto>(updated!));
        }
        catch (Exception ex)
        {
            return Result<DepartmentDto>.FailureResult($"Error updating department: {ex.Message}");
        }
    }

    public async Task<Result> DeleteDepartmentAsync(int id)
    {
        try
        {
            var department = await unitOfWork.Departments.GetByIdAsync(id);
            if (department == null)
                return Result.FailureResult("Department not found");

            // Check if department has instructors
            var hasInstructors = await unitOfWork.Instructors.AnyAsync(i => i.DepartmentId == id);
            if (hasInstructors)
                return Result.FailureResult("Cannot delete department with assigned instructors");

            // Check if department has courses
            var hasCourses = await unitOfWork.Courses.AnyAsync(c => c.DepartmentId == id);
            if (hasCourses)
                return Result.FailureResult("Cannot delete department with assigned courses");

            unitOfWork.Departments.Remove(department);
            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error deleting department: {ex.Message}");
        }
    }
}
