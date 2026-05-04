using AI.TaskProcessingPlatform.Application.Features.Auth.Login;
using FluentValidation;

namespace AI.TaskProcessingPlatform.Application.Validators.Auth;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.UsernameOrEmail)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Password)
            .NotEmpty();
    }
}
