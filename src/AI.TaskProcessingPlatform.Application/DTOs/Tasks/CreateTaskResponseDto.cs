using AI.TaskProcessingPlatform.Domain.Enums;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Application.DTOs.Tasks;

public sealed record CreateTaskResponseDto(
    Guid TaskId,
    DomainTaskStatus Status,
    DateTime CreatedAt);
