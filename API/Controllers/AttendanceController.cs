using System.ComponentModel.DataAnnotations;
using API.Contracts;
using API.Infrastructure;
using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/attendance")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class AttendanceController(ICourseSessionService service, PagedQueries queries) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PageResponse<AttendanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PageResponse<AttendanceDto>>> GetAll([FromQuery] PageRequest paging, [FromQuery, Range(1, int.MaxValue)] int? courseSessionId,
        CancellationToken cancellationToken) =>
        Ok(await queries.GetAttendanceAsync(paging, courseSessionId, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<AttendanceDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AttendanceDto>> Get([FromRoute] int id, CancellationToken cancellationToken)
    {
        var result = await queries.GetAttendanceByIdAsync(id, cancellationToken);
        return result.Success ? Ok(result.Data) : result.ToProblem(this);
    }

    [HttpPost]
    [ProducesResponseType<AttendanceDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AttendanceDto>> Add([FromBody] AttendanceCreateRequest request)
    {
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
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] AttendanceUpdateRequest request)
    {
        var result = await service.UpdateAttendanceAsync(new AttendanceUpdateDto
        {
            Id = id,
            Grade = request.Grade,
            Notes = request.Notes,
        });
        return result.Success ? NoContent() : result.ToProblem(this);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var result = await service.DeleteAttendanceAsync(id);
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
