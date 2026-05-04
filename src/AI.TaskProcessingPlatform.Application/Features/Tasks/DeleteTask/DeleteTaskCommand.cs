using MediatR;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.DeleteTask;

public sealed record DeleteTaskCommand(Guid TaskId) : IRequest;
