using AI.TaskProcessingPlatform.Application.DTOs.Users;

namespace AI.TaskProcessingPlatform.Application.DTOs.Auth;

public sealed record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime RefreshTokenExpiresAtUtc,
    UserProfileDto User);
