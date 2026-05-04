namespace AI.TaskProcessingPlatform.Application.DTOs.Auth;

public sealed record RegisterRequestDto(
    string Username,
    string Email,
    string Password);
