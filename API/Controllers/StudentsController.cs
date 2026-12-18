namespace API.Controllers;

[Route("api/students")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status500InternalServerError)]
public sealed class StudentsController(IStudentService service, PagedQueries queries) : BaseApiController
{
    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<PageResponse<StudentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PageResponse<StudentDto>>> GetAll([FromQuery] PageRequest paging,
        CancellationToken cancellationToken) =>
        Ok(await queries.GetStudentsAsync(paging, cancellationToken));

    [HttpGet("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<StudentDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<StudentDto>> Get([FromRoute] int id)
    {
        var result = await service.GetStudentByIdAsync(id);
        return FromResult(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<StudentDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<StudentDto>> Add([FromBody] StudentCreateDto request)
    {
        var result = await service.CreateStudentAsync(request);
        return FromResult(result, data => CreatedAtAction(nameof(Get), new { id = data.Id }, data));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] StudentCreateDto request)
    {
        var result = await service.UpdateStudentAsync(new StudentUpdateDto
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Phone = request.Phone,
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
        var result = await service.DeleteStudentAsync(id);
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
        var result = await restore.RestoreStudentAsync(id, cancellationToken);
        return FromResult(result);
    }
}
