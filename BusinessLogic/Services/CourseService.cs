using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Course;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;
using FluentValidation;
using MapsterMapper;

namespace BusinessLogic.Services;

public class CourseService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IValidator<CourseCreateDto> createValidator,
    IValidator<CourseUpdateDto> updateValidator) : ICourseService
{
    public async Task<Result<List<CourseDto>>> GetAllCoursesAsync()
    {
        try
        {
            var courses = await unitOfWork.Courses.GetAllWithDetailsAsync();
            var dtos = mapper.Map<List<CourseDto>>(courses);
            return Result<List<CourseDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<CourseDto>>.FailureResult($"Error retrieving courses: {ex.Message}");
        }
    }

    public async Task<Result<CourseDto>> GetCourseByIdAsync(int id)
    {
        try
        {
            var course = await unitOfWork.Courses.GetCourseWithDetailsAsync(id);

            if (course == null)
                return Result<CourseDto>.FailureResult("Course not found");

            return Result<CourseDto>.SuccessResult(mapper.Map<CourseDto>(course));
        }
        catch (Exception ex)
        {
            return Result<CourseDto>.FailureResult($"Error retrieving course: {ex.Message}");
        }
    }

    public async Task<Result<List<CourseDto>>> GetCoursesByDepartmentAsync(int departmentId)
    {
        try
        {
            var courses = await unitOfWork.Courses.GetCoursesByDepartmentAsync(departmentId);
            var dtos = mapper.Map<List<CourseDto>>(courses);
            return Result<List<CourseDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<CourseDto>>.FailureResult($"Error retrieving courses: {ex.Message}");
        }
    }

    public async Task<Result<List<CourseDto>>> GetCoursesByInstructorAsync(int instructorId)
    {
        try
        {
            var courses = await unitOfWork.Courses.GetCoursesByInstructorAsync(instructorId);
            var dtos = mapper.Map<List<CourseDto>>(courses);
            return Result<List<CourseDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<CourseDto>>.FailureResult($"Error retrieving courses: {ex.Message}");
        }
    }

    public async Task<Result<CourseDto>> CreateCourseAsync(CourseCreateDto dto)
    {
        try
        {
            var validationResult = await createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<CourseDto>.ValidationFailure(errors);
            }


            var departmentExists = await unitOfWork.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
                return Result<CourseDto>.ValidationFailure(["Selected department does not exist"]);

            var instructorExists = await unitOfWork.Instructors.AnyAsync(i => i.Id == dto.InstructorId);
            if (!instructorExists)
                return Result<CourseDto>.ValidationFailure(["Selected instructor does not exist"]);

            var course = mapper.Map<Course>(dto);

            await unitOfWork.Courses.AddAsync(course);
            await unitOfWork.SaveChangesAsync();


            var createdCourse = await unitOfWork.Courses.GetCourseWithDetailsAsync(course.Id);
            return Result<CourseDto>.SuccessResult(mapper.Map<CourseDto>(createdCourse!));
        }
        catch (Exception ex)
        {
            return Result<CourseDto>.FailureResult($"Error creating course: {ex.Message}");
        }
    }

    public async Task<Result<CourseDto>> UpdateCourseAsync(CourseUpdateDto dto)
    {
        try
        {
            var course = await unitOfWork.Courses.GetByIdAsync(dto.Id);
            if (course == null)
                return Result<CourseDto>.FailureResult("Course not found");

            var validationResult = await updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<CourseDto>.ValidationFailure(errors);
            }


            var departmentExists = await unitOfWork.Departments.AnyAsync(d => d.Id == dto.DepartmentId);
            if (!departmentExists)
                return Result<CourseDto>.ValidationFailure(["Selected department does not exist"]);

            var instructorExists = await unitOfWork.Instructors.AnyAsync(i => i.Id == dto.InstructorId);
            if (!instructorExists)
                return Result<CourseDto>.ValidationFailure(["Selected instructor does not exist"]);

            mapper.Map(dto, course);

            unitOfWork.Courses.Update(course);
            await unitOfWork.SaveChangesAsync();

            var updatedCourse = await unitOfWork.Courses.GetCourseWithDetailsAsync(course.Id);
            return Result<CourseDto>.SuccessResult(mapper.Map<CourseDto>(updatedCourse!));
        }
        catch (Exception ex)
        {
            return Result<CourseDto>.FailureResult($"Error updating course: {ex.Message}");
        }
    }

    public async Task<Result> DeleteCourseAsync(int id)
    {
        try
        {
            var course = await unitOfWork.Courses.GetByIdAsync(id);
            if (course == null)
                return Result.FailureResult("Course not found");

            // Check if course has enrolled students
            var hasStudents = await unitOfWork.CourseStudents.AnyAsync(cs => cs.CourseId == id);
            if (hasStudents)
                return Result.FailureResult("Cannot delete course with enrolled students");

            // Check if course has sessions
            var hasSessions = await unitOfWork.CourseSessions.AnyAsync(cs => cs.CourseId == id);
            if (hasSessions)
                return Result.FailureResult("Cannot delete course with existing sessions");

            unitOfWork.Courses.Remove(course);
            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error deleting course: {ex.Message}");
        }
    }
}
