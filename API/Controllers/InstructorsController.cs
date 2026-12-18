using API.Auth;
using API.Contracts;
using API.Infrastructure;
using BusinessLogic.DTOs.Instructor;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/instructors")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class InstructorsController(IInstructorService service, PagedQueries queries) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<PageResponse<InstructorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PageResponse<InstructorDto>>> GetAll([FromQuery] PageRequest paging,
        CancellationToken cancellationToken) =>
        Ok(await queries.GetInstructorsAsync(paging, cancellationToken));

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<InstructorDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InstructorDto>> Get([FromRoute] int id)
    {
        var result = await service.GetInstructorByIdAsync(id);
        return result.Success ? Ok(result.Data) : result.ToProblem(this);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<InstructorDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<InstructorDto>> Add([FromBody] InstructorCreateDto request)
    {
        var result = await service.CreateInstructorAsync(request);
        return result.Success
            ? CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result.Data)
            : result.ToProblem(this);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] InstructorCreateDto request)
    {
        var result = await service.UpdateInstructorAsync(new InstructorUpdateDto
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
            DepartmentId = request.DepartmentId,
        });
        return result.Success ? NoContent() : result.ToProblem(this);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var result = await service.DeleteInstructorAsync(id);
        return result.Success ? NoContent() : result.ToProblem(this);
    }

    [HttpPut("{id:int}/restore")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Restore([FromRoute] int id, [FromServices] ResourceRestoreService restore,
        CancellationToken cancellationToken)
    {
        var result = await restore.RestoreInstructorAsync(id, cancellationToken);
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
