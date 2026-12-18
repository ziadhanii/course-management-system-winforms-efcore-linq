using BusinessLogic.DTOs.Department;

namespace API.Controllers;

[Route("api/departments")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class DepartmentsController(IDepartmentService service, PagedQueries queries) : BaseApiController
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
        return FromResult(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<DepartmentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DepartmentDto>> Add([FromBody] DepartmentCreateDto request)
    {
        var result = await service.CreateDepartmentAsync(request);
        return FromResult(result, data => CreatedAtAction(nameof(Get), new { id = data.Id }, data));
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
        return FromResult(result, _ => NoContent());
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var result = await service.DeleteDepartmentAsync(id);
        return FromResult(result);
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
        return FromResult(result);
    }
}
