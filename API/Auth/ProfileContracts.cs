using System.ComponentModel.DataAnnotations;

namespace API.Auth;

public sealed class ProfileRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; init; } = string.Empty;

    [EmailAddress, StringLength(254)]
    public string? ContactEmail { get; init; }

    [Phone, StringLength(25)]
    public string? Phone { get; init; }
}

public sealed class ChangePasswordRequest
{
    [Required, StringLength(128)]
    public string CurrentPassword { get; init; } = string.Empty;

    [Required, StringLength(128, MinimumLength = 12)]
    public string NewPassword { get; init; } = string.Empty;
}

public sealed record ProfileAccount(string Id, string FirstName, string LastName, string? LoginEmail,
    string? ContactEmail, string? Phone, IReadOnlyList<string> Roles);

public sealed record LinkedProfile(int Id, string FirstName, string LastName, string? Phone);

public sealed record ProfileResponse(ProfileAccount Account, LinkedProfile? Student, LinkedProfile? Instructor);
