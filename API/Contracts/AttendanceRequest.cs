using System.ComponentModel.DataAnnotations;

namespace API.Contracts;

public class AttendanceUpdateRequest
{
    public int? Grade { get; init; }

    [StringLength(500)]
    public string? Notes { get; init; }
}

public sealed class AttendanceCreateRequest : AttendanceUpdateRequest
{
    [Range(1, int.MaxValue)]
    public int CourseSessionId { get; init; }

    [Range(1, int.MaxValue)]
    public int StudentId { get; init; }
}
