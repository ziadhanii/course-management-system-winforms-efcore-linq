using System.ComponentModel.DataAnnotations;

namespace API.Auth;

public sealed class Credentials
{
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(128)]
    public string Password { get; init; } = string.Empty;
}

public sealed class RefreshRequest
{
    [Required, StringLength(43, MinimumLength = 43)]
    public string RefreshToken { get; init; } = string.Empty;
}

public sealed record AccountResponse(string Id, string Email, IReadOnlyList<string> Roles);
public sealed record TokenResponse(string AccessToken, DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken, DateTimeOffset RefreshTokenExpiresAt);
