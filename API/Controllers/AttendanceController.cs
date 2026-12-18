using System.ComponentModel.DataAnnotations;
using API.Auth;
using API.Contracts;
using API.Infrastructure;
using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/attendance")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class AttendanceController(ICourseSessionService service, PagedQueries queries, CourseAccess access) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.CourseMembers)]
    [ProducesResponseType<PageResponse<AttendanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PageResponse<AttendanceDto>>> GetAll([FromQuery] PageRequest paging, [FromQuery, Range(1, int.MaxValue)] int? courseSessionId,
        CancellationToken cancellationToken)
    {
        return Ok(await queries.GetAttendanceAsync(await access.AttendanceAsync(), paging, courseSessionId, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.CourseMembers)]
    [ProducesResponseType<AttendanceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttendanceDto>> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await queries.GetAttendanceByIdAsync(await access.AttendanceAsync(), id, cancellationToken);
        return result.Success ? Ok(result.Data) : result.ToProblem(this);
    }

    [HttpPost]
    [Authorize(Roles = Roles.CourseStaff)]
    [ProducesResponseType<AttendanceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AttendanceDto>> Add([FromBody] AttendanceCreateRequest request, CancellationToken cancellationToken) =>
        await access.WriteAsync<ActionResult<AttendanceDto>>(async () =>
    {
        if (!await access.CanManageSessionAsync(request.CourseSessionId))
            return NotFound();
        if (!await access.IsEnrolledForSessionAsync(request.CourseSessionId, request.StudentId))
        {
            ModelState.AddModelError("studentId", "This student is not enrolled in the session's course.");
            return ValidationProblem(ModelState);
        }

        var result = await service.AddAttendanceAsync(new AttendanceCreateDto
        {
            CourseSessionId = request.CourseSessionId,
            StudentId = request.StudentId,
            Grade = request.Grade,
            Notes = request.Notes,
        });
        return result.Success
            ? CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result.Data)
            : result.ToProblem(this);
    }, cancellationToken);

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.CourseStaff)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] AttendanceUpdateRequest request, CancellationToken cancellationToken) =>
        await access.WriteAsync<IActionResult>(async () =>
    {
        if (!await access.CanManageAttendanceAsync(id))
            return NotFound();

        var result = await service.UpdateAttendanceAsync(new AttendanceUpdateDto
        {
            Id = id,
            Grade = request.Grade,
            Notes = request.Notes,
        });
        return result.Success ? NoContent() : result.ToProblem(this);
    }, cancellationToken);

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.CourseStaff)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken cancellationToken) =>
        await access.WriteAsync<IActionResult>(async () =>
    {
        if (!await access.CanManageAttendanceAsync(id))
            return NotFound();

        var result = await service.DeleteAttendanceAsync(id);
        return result.Success ? NoContent() : result.ToProblem(this);
    }, cancellationToken);

    [HttpPut("{id:int}/restore")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Restore([FromRoute] int id, [FromServices] ResourceRestoreService restore,
        CancellationToken cancellationToken)
    {
        var result = await restore.RestoreAttendanceAsync(id, cancellationToken);
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
