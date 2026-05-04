using AI.TaskProcessingPlatform.Application.Features.Auth.Register;
using AI.TaskProcessingPlatform.Domain.Constants;
using FluentValidation;

namespace AI.TaskProcessingPlatform.Application.Validators.Auth;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Username)
            .NotEmpty()
            .MinimumLength(SecurityConstants.MinUsernameLength)
            .MaximumLength(SecurityConstants.MaxUsernameLength)
            .Matches("^[a-zA-Z0-9._-]+$")
            .WithMessage("Username can only contain letters, numbers, dot, underscore, and hyphen.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(SecurityConstants.MinPasswordLength)
            .MaximumLength(SecurityConstants.MaxPasswordLength);

        if (SecurityConstants.RequireUppercase)
        {
            RuleFor(x => x.Password)
                .Matches("[A-Z]")
                .WithMessage("Password must contain at least one uppercase letter.");
        }

        if (SecurityConstants.RequireLowercase)
        {
            RuleFor(x => x.Password)
                .Matches("[a-z]")
                .WithMessage("Password must contain at least one lowercase letter.");
        }

        if (SecurityConstants.RequireDigit)
        {
            RuleFor(x => x.Password)
                .Matches("[0-9]")
                .WithMessage("Password must contain at least one digit.");
        }

        if (SecurityConstants.RequireSpecialCharacter)
        {
            RuleFor(x => x.Password)
                .Matches(@"[^a-zA-Z0-9]")
                .WithMessage("Password must contain at least one special character.");
        }
    }
}
