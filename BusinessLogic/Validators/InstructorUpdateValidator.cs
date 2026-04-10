using BusinessLogic.DTOs.Instructor;
using FluentValidation;

namespace BusinessLogic.Validators;

public class InstructorUpdateValidator : AbstractValidator<InstructorUpdateDto>
{
    public InstructorUpdateValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid instructor ID");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters");

        RuleFor(x => x.Phone)
            .MaximumLength(11).WithMessage("Phone number cannot exceed 11 characters")
            .Matches(@"^[0-9]*$").WithMessage("Phone number must contain only digits")
            .When(x => !string.IsNullOrEmpty(x.Phone));

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("Please select a department");
    }
}
