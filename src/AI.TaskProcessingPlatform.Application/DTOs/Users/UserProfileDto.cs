using AI.TaskProcessingPlatform.Domain.Enums;

namespace AI.TaskProcessingPlatform.Application.DTOs.Users;

public sealed record UserProfileDto(
    Guid Id,
    string Username,
    string Email,
    UserRole Role,
    bool IsActive,
    DateTime CreatedAt,
    DateTime? LastLoginAt);
