using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.CancelTask;

public sealed record CancelTaskCommand(Guid TaskId) : IRequest<TaskDetailsDto>;
