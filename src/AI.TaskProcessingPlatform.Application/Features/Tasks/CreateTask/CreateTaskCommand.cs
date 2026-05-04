using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Domain.Enums;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.CreateTask;

public sealed record CreateTaskCommand(
    TaskType Type,
    string? CustomTypeName,
    string InputData,
    DateTime? StartedAt,
    DateTime? CompletedAt) : IRequest<CreateTaskResponseDto>;
