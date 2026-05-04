using AI.TaskProcessingPlatform.Domain.Enums;

namespace AI.TaskProcessingPlatform.Application.DTOs.Messaging;

public sealed record TaskCreatedMessageDto(
    Guid TaskId,
    Guid UserId,
    TaskType TaskType,
    string? CustomTypeName,
    string InputData,
    DateTime CreatedAt);
