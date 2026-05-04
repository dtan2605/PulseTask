using AI.TaskProcessingPlatform.Domain.Enums;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Application.DTOs.Tasks;

public sealed record TaskListItemDto(
    Guid TaskId,
    TaskType Type,
    string? CustomTypeName,
    DomainTaskStatus Status,
    string InputData,
    string? OutputPreview,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? CompletedAt);
