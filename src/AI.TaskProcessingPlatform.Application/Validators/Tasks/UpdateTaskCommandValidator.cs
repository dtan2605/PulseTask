using AI.TaskProcessingPlatform.Application.Features.Tasks.UpdateTask;
using AI.TaskProcessingPlatform.Domain.Constants;
using FluentValidation;

namespace AI.TaskProcessingPlatform.Application.Validators.Tasks;

public sealed class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x => x.TaskId)
            .NotEmpty();

        RuleFor(x => x.Type)
            .IsInEnum();

        RuleFor(x => x.CustomTypeName)
            .MaximumLength(TaskConstants.MaxCustomTaskTypeNameLength);

        When(x => x.Type == AI.TaskProcessingPlatform.Domain.Enums.TaskType.Custom, () =>
        {
            RuleFor(x => x.CustomTypeName)
                .NotEmpty()
                .MaximumLength(TaskConstants.MaxCustomTaskTypeNameLength);
        });

        RuleFor(x => x.InputData)
            .NotEmpty()
            .MaximumLength(TaskConstants.MaxTaskInputLength);
    }
}
