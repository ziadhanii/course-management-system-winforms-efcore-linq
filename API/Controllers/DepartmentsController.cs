using API.Auth;
using API.Contracts;
using API.Infrastructure;
using BusinessLogic.DTOs.Department;
using BusinessLogic.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/departments")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class DepartmentsController(IDepartmentService service, PagedQueries queries) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<PageResponse<DepartmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PageResponse<DepartmentDto>>> GetAll([FromQuery] PageRequest paging,
        CancellationToken cancellationToken) =>
        Ok(await queries.GetDepartmentsAsync(paging, cancellationToken));

    [HttpGet("{id:int}")]
    [ProducesResponseType<DepartmentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DepartmentDto>> Get([FromRoute] int id)
    {
        var result = await service.GetDepartmentByIdAsync(id);
        return result.Success ? Ok(result.Data) : result.ToProblem(this);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<DepartmentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DepartmentDto>> Add([FromBody] DepartmentCreateDto request)
    {
        var result = await service.CreateDepartmentAsync(request);
        return result.Success
            ? CreatedAtAction(nameof(Get), new { id = result.Data!.Id }, result.Data)
            : result.ToProblem(this);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] DepartmentCreateDto request)
    {
        var result = await service.UpdateDepartmentAsync(new DepartmentUpdateDto
        {
            Id = id,
            Name = request.Name,
            Location = request.Location,
            ManagerId = request.ManagerId,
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
        var result = await service.DeleteDepartmentAsync(id);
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
        var result = await restore.RestoreDepartmentAsync(id, cancellationToken);
        return result.Success ? NoContent() : result.ToProblem(this);
    }
}
