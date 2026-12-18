namespace API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    // The shared WinForms Result has messages, not typed error codes. Only expose known public messages.
    private static readonly HashSet<string> NotFoundMessages =
    [
        "Course not found", "Session not found", "Department not found", "Instructor not found",
        "Student not found", "Attendance record not found", "Record not found", "Student is not enrolled in this course"
    ];

    private static readonly HashSet<string> ConflictMessages =
    [
        "Cannot delete course with enrolled students", "Cannot delete course with existing sessions",
        "Cannot delete department with assigned instructors", "Cannot delete department with assigned courses",
        "Cannot delete instructor assigned to courses", "Cannot delete instructor who is a department manager",
        "Cannot delete student with active course enrollments", "Cannot delete session with attendance records",
        "Student is already enrolled in this course", "Cannot delete student with attendance records",
        "Cannot delete instructor with course sessions", "Cannot move a session with attendance records",
        "Cannot restore while a required record is deleted or an active record already exists"
    ];

    private const string DuplicateAttendance = "Attendance record already exists for this student";

    protected ActionResult FromResult<T>(Result<T> result, Func<T, ActionResult>? onSuccess = null) =>
        result.Success
            ? onSuccess is null ? Ok(result.Data) : onSuccess(result.Data!)
            : ToProblem(result.ErrorMessage, result.ValidationErrors);

    protected ActionResult FromResult(Result result) =>
        result.Success ? NoContent() : ToProblem(result.ErrorMessage, result.ValidationErrors);

    private ObjectResult ToProblem(string? error, IReadOnlyCollection<string> validationErrors)
    {
        if (validationErrors.Contains(DuplicateAttendance))
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: DuplicateAttendance);

        if (validationErrors.Count > 0)
        {
            // Shared services preserve the messages, but discard the original field names.
            foreach (var message in validationErrors)
                ModelState.AddModelError(string.Empty, message);
            return (ObjectResult)ValidationProblem(ModelState);
        }

        if (error is not null && NotFoundMessages.Contains(error))
            return Problem(statusCode: StatusCodes.Status404NotFound, detail: error);

        if (error is not null && ConflictMessages.Contains(error))
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: error);

        return Problem(statusCode: StatusCodes.Status500InternalServerError,
            detail: "The operation could not be completed.");
    }
}
