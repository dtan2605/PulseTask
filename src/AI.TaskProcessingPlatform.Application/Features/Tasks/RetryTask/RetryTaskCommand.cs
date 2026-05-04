using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.RetryTask;

public sealed record RetryTaskCommand(Guid TaskId) : IRequest<TaskDetailsDto>;
