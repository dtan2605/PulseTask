using AI.TaskProcessingPlatform.Application.Features.Auth.RefreshToken;
using AI.TaskProcessingPlatform.Domain.Constants;
using FluentValidation;

namespace AI.TaskProcessingPlatform.Application.Validators.Auth;

public sealed class RefreshTokenCommandValidator : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .Length(SecurityConstants.RefreshTokenLength);
    }
}
