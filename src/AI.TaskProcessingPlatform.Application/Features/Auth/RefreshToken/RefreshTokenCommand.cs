using AI.TaskProcessingPlatform.Application.DTOs.Auth;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Auth.RefreshToken;

public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponseDto>;
