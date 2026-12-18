using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Instructor;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;
using FluentValidation;
using MapsterMapper;

namespace BusinessLogic.Services;

public class InstructorService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IValidator<InstructorCreateDto> createValidator,
    IValidator<InstructorUpdateDto> updateValidator) : IInstructorService
{
    public async Task<Result<List<InstructorDto>>> GetAllInstructorsAsync()
    {
        try
        {
            var instructors = await unitOfWork.Instructors.GetAllWithDepartmentAsync();
            var dtos = mapper.Map<List<InstructorDto>>(instructors);
            return Result<List<InstructorDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<InstructorDto>>.FailureResult($"Error retrieving instructors: {ex.Message}");
        }
    }

    public async Task<Result<InstructorDto>> GetInstructorByIdAsync(int id)
    {
        try
        {
            var instructor = await unitOfWork.Instructors.GetInstructorWithCoursesAsync(id);
            if (instructor == null)
                return Result<InstructorDto>.FailureResult("Instructor not found");

            return Result<InstructorDto>.SuccessResult(mapper.Map<InstructorDto>(instructor));
        }
        catch (Exception ex)
        {
            return Result<InstructorDto>.FailureResult($"Error retrieving instructor: {ex.Message}");
        }
    }

    public async Task<Result<List<InstructorDto>>> GetInstructorsByDepartmentAsync(int departmentId)
    {
        try
        {
            var instructors = await unitOfWork.Instructors.GetInstructorsByDepartmentAsync(departmentId);
            var dtos = mapper.Map<List<InstructorDto>>(instructors);
            return Result<List<InstructorDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<InstructorDto>>.FailureResult($"Error retrieving instructors: {ex.Message}");
        }
    }

    public async Task<Result<InstructorDto>> CreateInstructorAsync(InstructorCreateDto dto)
    {
        try
        {
            var validationResult = await createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<InstructorDto>.ValidationFailure(errors);
            }


            var departmentExists = await unitOfWork.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
                return Result<InstructorDto>.ValidationFailure(["Selected department does not exist"]);

            var instructor = mapper.Map<Instructor>(dto);

            await unitOfWork.Instructors.AddAsync(instructor);
            await unitOfWork.SaveChangesAsync();

            var created = await unitOfWork.Instructors.GetInstructorWithCoursesAsync(instructor.Id);
            return Result<InstructorDto>.SuccessResult(mapper.Map<InstructorDto>(created!));
        }
        catch (Exception ex)
        {
            return Result<InstructorDto>.FailureResult($"Error creating instructor: {ex.Message}");
        }
    }

    public async Task<Result<InstructorDto>> UpdateInstructorAsync(InstructorUpdateDto dto)
    {
        try
        {
            var instructor = await unitOfWork.Instructors.GetByIdAsync(dto.Id);
            if (instructor == null)
                return Result<InstructorDto>.FailureResult("Instructor not found");

            var validationResult = await updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<InstructorDto>.ValidationFailure(errors);
            }


            var departmentExists = await unitOfWork.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
                return Result<InstructorDto>.ValidationFailure(["Selected department does not exist"]);

            mapper.Map(dto, instructor);

            unitOfWork.Instructors.Update(instructor);
            await unitOfWork.SaveChangesAsync();

            var updated = await unitOfWork.Instructors.GetInstructorWithCoursesAsync(instructor.Id);
            return Result<InstructorDto>.SuccessResult(mapper.Map<InstructorDto>(updated!));
        }
        catch (Exception ex)
        {
            return Result<InstructorDto>.FailureResult($"Error updating instructor: {ex.Message}");
        }
    }

    public async Task<Result> DeleteInstructorAsync(int id)
    {
        try
        {
            var instructor = await unitOfWork.Instructors.GetByIdAsync(id);
            if (instructor == null)
                return Result.FailureResult("Instructor not found");

            // Check if instructor has courses
            var hasCourses = await unitOfWork.Courses.AnyAsync(c => c.InstructorId == id);
            if (hasCourses)
                return Result.FailureResult("Cannot delete instructor assigned to courses");

            // Check if instructor is a department manager
            var isManager = await unitOfWork.Departments.AnyAsync(d => d.ManagerId == id);
            if (isManager)
                return Result.FailureResult("Cannot delete instructor who is a department manager");

            if (await unitOfWork.CourseSessions.AnyAsync(x => x.InstructorId == id))
                return Result.FailureResult("Cannot delete instructor with course sessions");

            unitOfWork.Instructors.Remove(instructor);
            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error deleting instructor: {ex.Message}");
        }
    }
}
