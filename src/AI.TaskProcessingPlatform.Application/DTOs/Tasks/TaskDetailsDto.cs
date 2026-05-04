using AI.TaskProcessingPlatform.Domain.Enums;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Application.DTOs.Tasks;

public sealed record TaskDetailsDto(
    Guid TaskId,
    Guid UserId,
    TaskType Type,
    string? CustomTypeName,
    DomainTaskStatus Status,
    string InputData,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? StartedAt,
    DateTime? CompletedAt,
    TaskResultDto? Result);
