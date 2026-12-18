using API.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers;

[ApiController]
[Authorize]
[Route("api/profile")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ProfileController(ProfileService profiles) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType<ProfileResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ProfileResponse>> Get()
    {
        var user = await profiles.GetCurrentUserAsync(User);
        return user is null ? Unauthorized() : Ok(await profiles.ReadAsync(user, includeContact: true));
    }

    [HttpPut("me")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update([FromBody] ProfileRequest request)
    {
        var user = await profiles.GetCurrentUserAsync(User);
        return user is null ? Unauthorized() : ToResponse(await profiles.UpdateAsync(user, request), "profile");
    }

    [HttpPut("me/password")]
    [EnableRateLimiting("auth")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var user = await profiles.GetCurrentUserAsync(User);
        return user is null ? Unauthorized() : ToResponse(await profiles.ChangePasswordAsync(user, request), "password");
    }

    [HttpGet("{accountId}")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<ProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileResponse>> GetById([FromRoute] string accountId)
    {
        var profile = await profiles.GetByIdAsync(accountId);
        return profile is null ? NotFound() : Ok(profile);
    }

    [HttpGet("students/{studentId:int}")]
    [Authorize(Roles = Roles.CourseStaff)]
    [ProducesResponseType<ProfileResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProfileResponse>> GetStudent([FromRoute] int studentId, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByStudentAsync(studentId, cancellationToken);
        return profile is null ? NotFound() : Ok(profile);
    }

    private IActionResult ToResponse(IdentityResult result, string field)
    {
        if (result.Succeeded)
            return NoContent();
        foreach (var error in result.Errors)
            ModelState.AddModelError(field, error.Description);
        return ValidationProblem(ModelState);
    }
}
