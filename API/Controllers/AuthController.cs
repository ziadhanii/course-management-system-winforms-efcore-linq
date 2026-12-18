using API.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace API.Controllers;

[ApiController]
[Route("api/auth")]
[EnableRateLimiting("auth")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    [HttpPost("register")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AccountResponse>> Register(Credentials request, CancellationToken cancellationToken)
    {
        var (user, result) = await auth.CreateAsync(request.Email, request.Password, Roles.Student, null, cancellationToken);
        if (user is not null)
            return StatusCode(StatusCodes.Status201Created, new AccountResponse(user.Id, user.Email!, [Roles.Student]));

        if (result.Errors.Any(x => x.Code is "DuplicateEmail" or "DuplicateUserName"))
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "An account with this email already exists.");

        foreach (var error in result.Errors)
            ModelState.AddModelError(error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password" : "email",
                error.Description);
        return ValidationProblem(ModelState);
    }

    [HttpPost("login")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Login(Credentials request, CancellationToken cancellationToken)
    {
        var tokens = await auth.LoginAsync(request, cancellationToken);
        return tokens is null
            ? Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Invalid credentials or account temporarily locked.")
            : Ok(tokens);
    }

    [HttpPost("refresh")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<TokenResponse>> Refresh(RefreshRequest request, CancellationToken cancellationToken)
    {
        var tokens = await auth.RefreshAsync(request.RefreshToken, cancellationToken);
        return tokens is null ? Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "Invalid refresh token.") : Ok(tokens);
    }

    [HttpPost("revoke-refresh-token")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RevokeRefreshToken(RefreshRequest request, CancellationToken cancellationToken)
    {
        await auth.RevokeAsync(request.RefreshToken, cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<AccountResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<AccountResponse>> Me()
    {
        var id = User.FindFirst("sub")?.Value;
        var account = id is null ? null : await auth.GetAccountAsync(id);
        return account is null ? Unauthorized() : Ok(account);
    }
}
