using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Domain.Enums;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.UpdateTask;

public sealed record UpdateTaskCommand(
    Guid TaskId,
    TaskType Type,
    string? CustomTypeName,
    string InputData,
    DateTime? StartedAt,
    DateTime? CompletedAt) : IRequest<TaskDetailsDto>;
