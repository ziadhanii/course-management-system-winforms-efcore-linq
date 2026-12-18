using System.ComponentModel.DataAnnotations;
using API.Contracts;
using API.Infrastructure;
using BusinessLogic.DTOs.CourseSession;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/course-sessions")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class CourseSessionsController(ICourseSessionService service, PagedQueries queries) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PageResponse<CourseSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PageResponse<CourseSessionDto>>> GetAll([FromQuery] PageRequest paging, [FromQuery, Range(1, int.MaxValue)] int? courseId,
        CancellationToken cancellationToken) =>
        Ok(await queries.GetCourseSessionsAsync(paging, courseId, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<CourseSessionDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CourseSessionDto>> Get([FromRoute] int id)
    {
        var result = await service.GetSessionByIdAsync(id);
        return result.Success ? Ok(result.Data) : result.ToProblem(this);
    }

    [HttpPost]
    [ProducesResponseType<CourseSessionDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CourseSessionDto>> Add([FromBody] SessionRequest request)
    {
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
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] SessionRequest request)
    {
        var result = await service.UpdateSessionAsync(new CourseSessionUpdateDto
        {
            Id = id,
            CourseId = request.CourseId,
            InstructorId = request.InstructorId,
            Date = request.Date!.Value,
            Title = request.Title,
        });
        return result.Success ? NoContent() : result.ToProblem(this);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var result = await service.DeleteSessionAsync(id);
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
