using BusinessLogic.DTOs.Course;
using FluentValidation;

namespace BusinessLogic.Validators;

public class CourseUpdateValidator : AbstractValidator<CourseUpdateDto>
{
    public CourseUpdateValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid course ID");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Course name is required")
            .MaximumLength(200).WithMessage("Course name cannot exceed 200 characters");

        RuleFor(x => x.Duration)
            .GreaterThan(0).WithMessage("Duration must be greater than zero");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("Please select a department");

        RuleFor(x => x.InstructorId)
            .GreaterThan(0).WithMessage("Please select an instructor");
    }
}
