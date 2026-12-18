using BusinessLogic.DTOs;
using BusinessLogic.DTOs.Course;
using BusinessLogic.DTOs.Student;
using BusinessLogic.Interfaces;
using DataAccess.Entities;
using DataAccess.Interfaces;
using FluentValidation;
using MapsterMapper;

namespace BusinessLogic.Services;

public class StudentService(
    IUnitOfWork unitOfWork,
    IMapper mapper,
    IValidator<StudentCreateDto> createValidator,
    IValidator<StudentUpdateDto> updateValidator) : IStudentService
{
    public async Task<Result<List<StudentDto>>> GetAllStudentsAsync()
    {
        try
        {
            var students = await unitOfWork.Students.GetAllAsync();
            var dtos = mapper.Map<List<StudentDto>>(students);
            return Result<List<StudentDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<StudentDto>>.FailureResult($"Error retrieving students: {ex.Message}");
        }
    }

    public async Task<Result<StudentDto>> GetStudentByIdAsync(int id)
    {
        try
        {
            var student = await unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
                return Result<StudentDto>.FailureResult("Student not found");

            return Result<StudentDto>.SuccessResult(mapper.Map<StudentDto>(student));
        }
        catch (Exception ex)
        {
            return Result<StudentDto>.FailureResult($"Error retrieving student: {ex.Message}");
        }
    }

    public async Task<Result<StudentWithCoursesDto>> GetStudentWithCoursesAsync(int id)
    {
        try
        {
            var student = await unitOfWork.Students.GetStudentWithCoursesAsync(id);

            if (student == null)
                return Result<StudentWithCoursesDto>.FailureResult("Student not found");

            var dto = new StudentWithCoursesDto
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                Phone = student.Phone ?? string.Empty,
                Courses = student.CourseStudents?
                    .Where(cs => cs.Course != null)
                    .Select(cs => new StudentCoursesDto
                    {
                        Name = cs.Course.Name,
                        Duration = cs.Course.Duration,
                        DepartmentName = cs.Course.Department?.Name ?? string.Empty,
                        InstructorName = cs.Course.Instructor != null
                            ? $"{cs.Course.Instructor.FirstName} {cs.Course.Instructor.LastName}"
                            : string.Empty
                    })
                    .ToList() ?? new List<StudentCoursesDto>()
            };

            return Result<StudentWithCoursesDto>.SuccessResult(dto);
        }
        catch (Exception ex)
        {
            return Result<StudentWithCoursesDto>
                .FailureResult($"Error retrieving student details: {ex.Message}");
        }
    }

    public async Task<Result<List<StudentDto>>> SearchStudentsAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllStudentsAsync();

            var students = await unitOfWork.Students.SearchStudentsAsync(searchTerm);
            var dtos = mapper.Map<List<StudentDto>>(students);
            return Result<List<StudentDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<StudentDto>>.FailureResult($"Error searching students: {ex.Message}");
        }
    }

    public async Task<Result<List<StudentDto>>> GetStudentsByCourseAsync(int courseId)
    {
        try
        {
            var students = await unitOfWork.Students.GetStudentsByCourseAsync(courseId);
            var dtos = mapper.Map<List<StudentDto>>(students);
            return Result<List<StudentDto>>.SuccessResult(dtos);
        }
        catch (Exception ex)
        {
            return Result<List<StudentDto>>.FailureResult($"Error retrieving students: {ex.Message}");
        }
    }

    public async Task<Result<StudentDto>> CreateStudentAsync(StudentCreateDto dto)
    {
        try
        {
            var validationResult = await createValidator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();

                return Result<StudentDto>.ValidationFailure(errors);
            }

            var student = mapper.Map<Student>(dto);

            await unitOfWork.Students.AddAsync(student);

            await unitOfWork.SaveChangesAsync();

            return Result<StudentDto>.SuccessResult(mapper.Map<StudentDto>(student));
        }
        catch (Exception ex)
        {
            return Result<StudentDto>.FailureResult($"Error creating student: {ex.Message}");
        }
    }

    public async Task<Result<StudentDto>> UpdateStudentAsync(StudentUpdateDto dto)
    {
        try
        {
            var student = await unitOfWork.Students.GetByIdAsync(dto.Id);
            if (student == null)
                return Result<StudentDto>.FailureResult("Student not found");

            var validationResult = await updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                return Result<StudentDto>.ValidationFailure(errors);
            }

            mapper.Map(dto, student);

            unitOfWork.Students.Update(student);
            await unitOfWork.SaveChangesAsync();

            return Result<StudentDto>.SuccessResult(mapper.Map<StudentDto>(student));
        }
        catch (Exception ex)
        {
            return Result<StudentDto>.FailureResult($"Error updating student: {ex.Message}");
        }
    }

    public async Task<Result> DeleteStudentAsync(int id)
    {
        try
        {
            var student = await unitOfWork.Students.GetByIdAsync(id);
            if (student == null)
                return Result.FailureResult("Student not found");

            // Check if student is enrolled in any courses
            var hasEnrollments = await unitOfWork.CourseStudents
                .AnyAsync(cs => cs.StudentId == id);
            if (hasEnrollments)
                return Result.FailureResult("Cannot delete student with active course enrollments");

            if (await unitOfWork.CourseSessionAttendances.AnyAsync(x => x.StudentId == id))
                return Result.FailureResult("Cannot delete student with attendance records");

            unitOfWork.Students.Remove(student);
            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error deleting student: {ex.Message}");
        }
    }

    public async Task<Result> EnrollStudentInCourseAsync(int studentId, int courseId)
    {
        try
        {
            var student = await unitOfWork.Students.GetByIdAsync(studentId);
            if (student == null)
                return Result.FailureResult("Student not found");

            var course = await unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return Result.FailureResult("Course not found");

            var isEnrolled = await unitOfWork.CourseStudents.IsStudentEnrolledAsync(courseId, studentId);
            if (isEnrolled)
                return Result.FailureResult("Student is already enrolled in this course");

            var deletedEnrollment = await unitOfWork.CourseStudents.GetDeletedEnrollmentAsync(courseId, studentId);
            if (deletedEnrollment is null)
                await unitOfWork.CourseStudents.AddAsync(new CourseStudent { CourseId = courseId, StudentId = studentId });
            else
                deletedEnrollment.IsDeleted = false;

            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error enrolling student: {ex.Message}");
        }
    }

    public async Task<Result> UnenrollStudentFromCourseAsync(int studentId, int courseId)
    {
        try
        {
            var enrollment = await unitOfWork.CourseStudents.GetEnrollmentAsync(courseId, studentId);
            if (enrollment == null)
                return Result.FailureResult("Student is not enrolled in this course");

            unitOfWork.CourseStudents.Remove(enrollment);
            await unitOfWork.SaveChangesAsync();

            return Result.SuccessResult();
        }
        catch (Exception ex)
        {
            return Result.FailureResult($"Error unenrolling student: {ex.Message}");
        }
    }
}
