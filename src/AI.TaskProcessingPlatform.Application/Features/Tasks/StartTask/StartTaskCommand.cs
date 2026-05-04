using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.StartTask;

public sealed record StartTaskCommand(Guid TaskId) : IRequest<TaskDetailsDto>;
