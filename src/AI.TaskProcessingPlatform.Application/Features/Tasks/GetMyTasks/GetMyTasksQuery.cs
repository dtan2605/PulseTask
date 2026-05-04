using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using MediatR;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.GetMyTasks;

public sealed record GetMyTasksQuery(DomainTaskStatus? Status = null) : IRequest<IReadOnlyList<TaskListItemDto>>;
