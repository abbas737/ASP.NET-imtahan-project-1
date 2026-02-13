using ASP.NET_16_TaskFlow_with_ownership.DTOs.TaskItems_DTOs;
using ASP.NET_16_TaskFlow_with_ownership.Models;
using FluentValidation;
using TaskStatus = ASP.NET_16_TaskFlow_with_ownership.Models.TaskStatus;

namespace ASP.NET_16_TaskFlow_with_ownership.Validations;

public class UpdateTaskItemValidator : AbstractValidator<UpdateTaskItemDto>
{
    public UpdateTaskItemValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MinimumLength(3).WithMessage("Task Item title must be at least 3 characters long");

        RuleFor(x => x.Status)
             
             .Must(s => new[] { TaskStatus.ToDo, TaskStatus.InProgress, TaskStatus.Done }.Contains(s))
             .WithMessage("Status must be one of: 0(ToDo), 1(InProgress), 2(Done)");

        RuleFor(x => x.Priority)
         
            .Must(p => new[] { TaskPriority.Low, TaskPriority.High, TaskPriority.medium }.Contains(p))
            .WithMessage("Priority must be one of: 0(Low), 1(Medium), 2(High)");
    }
}
