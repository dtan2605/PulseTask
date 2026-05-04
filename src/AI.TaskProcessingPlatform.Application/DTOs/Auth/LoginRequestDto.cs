namespace AI.TaskProcessingPlatform.Application.DTOs.Auth;

public sealed record LoginRequestDto(
    string UsernameOrEmail,
    string Password);
