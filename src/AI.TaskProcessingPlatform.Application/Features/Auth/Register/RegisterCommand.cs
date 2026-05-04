using AI.TaskProcessingPlatform.Application.DTOs.Auth;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Auth.Register;

public sealed record RegisterCommand(
    string Username,
    string Email,
    string Password) : IRequest<AuthResponseDto>;
