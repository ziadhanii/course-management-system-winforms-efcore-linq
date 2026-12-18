using System.ComponentModel.DataAnnotations;

namespace API.Contracts;

public sealed class SessionRequest
{
    [Range(1, int.MaxValue)]
    public int CourseId { get; init; }

    [Range(1, int.MaxValue)]
    public int InstructorId { get; init; }

    [Required]
    public DateTime? Date { get; init; }

    [Required, StringLength(200)]
    public string Title { get; init; } = string.Empty;
}
