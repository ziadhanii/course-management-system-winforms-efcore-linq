using BusinessLogic.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace API.Infrastructure;

internal static class ResultExtensions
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

    public static ObjectResult ToProblem<T>(this Result<T> result, ControllerBase controller) =>
        ToProblem(result.Success, result.ErrorMessage, result.ValidationErrors, controller);

    public static ObjectResult ToProblem(this Result result, ControllerBase controller) =>
        ToProblem(result.Success, result.ErrorMessage, result.ValidationErrors, controller);

    private static ObjectResult ToProblem(bool success, string? error, IReadOnlyCollection<string> validationErrors,
        ControllerBase controller)
    {
        if (success)
            throw new InvalidOperationException("Cannot convert a successful result to a problem.");

        if (validationErrors.Contains(DuplicateAttendance))
            return controller.Problem(statusCode: StatusCodes.Status409Conflict, detail: DuplicateAttendance);

        if (validationErrors.Count > 0)
        {
            // Shared services preserve the messages, but discard the original field names.
            foreach (var message in validationErrors)
                controller.ModelState.AddModelError(string.Empty, message);
            return (ObjectResult)controller.ValidationProblem(controller.ModelState);
        }

        if (error is not null && NotFoundMessages.Contains(error))
            return controller.Problem(statusCode: StatusCodes.Status404NotFound, detail: error);

        if (error is not null && ConflictMessages.Contains(error))
            return controller.Problem(statusCode: StatusCodes.Status409Conflict, detail: error);

        return controller.Problem(statusCode: StatusCodes.Status500InternalServerError,
            detail: "The operation could not be completed.");
    }
}
