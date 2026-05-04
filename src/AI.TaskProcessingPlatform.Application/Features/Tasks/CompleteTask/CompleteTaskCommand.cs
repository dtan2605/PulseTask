using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.CompleteTask;

public sealed record CompleteTaskCommand(Guid TaskId, string? OutputData) : IRequest<TaskDetailsDto>;
