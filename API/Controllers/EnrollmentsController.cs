using API.Auth;
using API.Contracts;
using API.Infrastructure;
using BusinessLogic.Interfaces;
using DataAccess.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers;

public sealed record EnrolledStudentResponse(int Id, string FirstName, string LastName);

[ApiController]
[Route("api/courses/{courseId:int}/students")]
public sealed class EnrollmentsController(IStudentService students, IUnitOfWork unitOfWork, CourseAccess access) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.CourseStaff)]
    [ProducesResponseType<PageResponse<EnrolledStudentResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PageResponse<EnrolledStudentResponse>>> GetAll([FromRoute] int courseId,
        [FromQuery] PageRequest paging, CancellationToken cancellationToken)
    {
        if (!await access.CanManageCourseAsync(courseId) || !await unitOfWork.Courses.AnyAsync(x => x.Id == courseId))
            return NotFound();

        var query = unitOfWork.CourseStudents.Query().AsNoTracking().Where(x => x.CourseId == courseId && (access.IsAdmin || x.Course.InstructorId == access.InstructorId))
            .OrderBy(x => x.StudentId).Select(x => new EnrolledStudentResponse(x.StudentId, x.Student.FirstName, x.Student.LastName));
        return Ok(await PagedQueries.ReadPageAsync(query, paging, cancellationToken));
    }

    [HttpPut("{studentId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Add([FromRoute] int courseId, [FromRoute] int studentId)
    {
        var result = await access.WriteAsync(() => students.EnrollStudentInCourseAsync(studentId, courseId), HttpContext.RequestAborted);
        return result.Success ? NoContent() : result.ToProblem(this);
    }

    [HttpDelete("{studentId:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete([FromRoute] int courseId, [FromRoute] int studentId)
    {
        var result = await students.UnenrollStudentFromCourseAsync(studentId, courseId);
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
