using API.Auth;
using API.Infrastructure;
using API.Contracts;
using BusinessLogic.DTOs.Course;
using DataAccess.Interfaces;
using Mapster;
using Microsoft.EntityFrameworkCore;
using BusinessLogic.DTOs.Student;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Authorize(Roles = Roles.Student)]
[Route("api/students/me")]
public sealed class StudentProfileController(IStudentService students, CourseAccess access, IUnitOfWork unitOfWork, TypeAdapterConfig mapster) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<StudentWithCoursesDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentWithCoursesDto>> Get()
    {
        if (await access.GetStudentIdAsync() is not int studentId)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "This account is not linked to a student profile.");
        var result = await students.GetStudentWithCoursesAsync(studentId);
        return result.Success ? Ok(result.Data) : result.ToProblem(this);
    }

    [HttpGet("courses")]
    [ProducesResponseType<PageResponse<CourseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PageResponse<CourseDto>>> GetCourses([FromQuery] PageRequest paging,
        CancellationToken cancellationToken)
    {
        if (await access.GetStudentIdAsync() is not int studentId)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "This account is not linked to a student profile.");

        var courses = unitOfWork.Courses.Query().AsNoTracking()
            .Where(x => x.CourseStudents.Any(enrollment => enrollment.StudentId == studentId))
            .OrderBy(x => x.Id).ProjectToType<CourseDto>(mapster);
        return Ok(await PagedQueries.ReadPageAsync(courses, paging, cancellationToken));
    }

    [HttpPut]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromBody] StudentCreateDto request)
    {
        if (await access.GetStudentIdAsync() is not int studentId)
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: "This account is not linked to a student profile.");
        var result = await students.UpdateStudentAsync(new StudentUpdateDto
        {
            Id = studentId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone
        });
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
