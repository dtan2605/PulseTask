using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.GetTaskById;

public sealed record GetTaskByIdQuery(Guid TaskId) : IRequest<TaskDetailsDto>;
