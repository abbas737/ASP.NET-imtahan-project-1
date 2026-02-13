using ASP.NET_16_TaskFlow_with_ownership.DTOs.Project_DTOs;
using FluentValidation;

namespace ASP.NET_16_TaskFlow_with_ownership.Validations;

public class CreateProjectValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectValidator()
    {
        
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Project Name is required")
            .MinimumLength(3).WithMessage("Project name must be at least 3 characters long");
    }
}
