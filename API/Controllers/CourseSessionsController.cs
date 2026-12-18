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
[Route("api/course-sessions")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class CourseSessionsController(ICourseSessionService service, PagedQueries queries, CourseAccess access) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.CourseMembers)]
    [ProducesResponseType<PageResponse<CourseSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PageResponse<CourseSessionDto>>> GetAll([FromQuery] PageRequest paging, [FromQuery, Range(1, int.MaxValue)] int? courseId,
        CancellationToken cancellationToken) =>
        Ok(await queries.GetCourseSessionsAsync(await access.SessionsAsync(), paging, courseId, cancellationToken));

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.CourseMembers)]
    [ProducesResponseType<CourseSessionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseSessionDto>> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await queries.GetSessionAsync(await access.SessionsAsync(), id, cancellationToken);
        return result.Success ? Ok(result.Data) : result.ToProblem(this);
    }

    [HttpPost]
    [Authorize(Roles = Roles.CourseStaff)]
    [ProducesResponseType<CourseSessionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CourseSessionDto>> Add([FromBody] SessionRequest request, CancellationToken cancellationToken) =>
        await access.WriteAsync<ActionResult<CourseSessionDto>>(async () =>
    {
        if (!access.IsAdmin && (request.InstructorId != access.InstructorId || !await access.CanManageCourseAsync(request.CourseId)))
            return Forbid();

        var result = await service.CreateSessionAsync(new CourseSessionCreateDto
        {
            CourseId = request.CourseId,
            InstructorId = request.InstructorId,
            Date = request.Date!.Value,
            Title = request.Title,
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
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SessionRequest request, CancellationToken cancellationToken) =>
        await access.WriteAsync<IActionResult>(async () =>
    {
        if (!await access.CanManageSessionAsync(id))
            return NotFound();
        if (!access.IsAdmin && (request.InstructorId != access.InstructorId || !await access.CanManageCourseAsync(request.CourseId)))
            return Forbid();
        var result = await service.UpdateSessionAsync(new CourseSessionUpdateDto
        {
            Id = id,
            CourseId = request.CourseId,
            InstructorId = request.InstructorId,
            Date = request.Date!.Value,
            Title = request.Title,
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
        if (!await access.CanManageSessionAsync(id))
            return NotFound();

        var result = await service.DeleteSessionAsync(id);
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
        var result = await restore.RestoreSessionAsync(id, cancellationToken);
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
