using BusinessLogic.DTOs.Department;
using FluentValidation;

namespace BusinessLogic.Validators;

public class DepartmentCreateValidator : AbstractValidator<DepartmentCreateDto>
{
    public DepartmentCreateValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Department name is required")
            .MaximumLength(100).WithMessage("Department name cannot exceed 100 characters");

        RuleFor(x => x.Location)
            .MaximumLength(200).WithMessage("Location cannot exceed 200 characters");

        RuleFor(x => x.ManagerId)
            .GreaterThan(0).WithMessage("Invalid manager ID")
            .When(x => x.ManagerId.HasValue);
    }
}
