using AI.TaskProcessingPlatform.Domain.Enums;

namespace AI.TaskProcessingPlatform.Application.DTOs.Tasks;

public sealed record CreateTaskRequestDto(
    TaskType Type,
    string? CustomTypeName,
    string InputData,
    DateTime? StartedAt,
    DateTime? CompletedAt);
