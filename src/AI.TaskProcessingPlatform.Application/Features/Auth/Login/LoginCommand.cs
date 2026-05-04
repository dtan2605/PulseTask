using AI.TaskProcessingPlatform.Application.DTOs.Auth;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Auth.Login;

public sealed record LoginCommand(
    string UsernameOrEmail,
    string Password) : IRequest<AuthResponseDto>;
