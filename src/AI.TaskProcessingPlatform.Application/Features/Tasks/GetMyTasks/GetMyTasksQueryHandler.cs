using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Application.Services.Security;
using MediatR;
using ICurrentUserService = AI.TaskProcessingPlatform.Application.Interfaces.Security.ICurrentUserService;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.GetMyTasks;

public sealed class GetMyTasksQueryHandler : IRequestHandler<GetMyTasksQuery, IReadOnlyList<TaskListItemDto>>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ITaskItemRepository _taskItemRepository;

    public GetMyTasksQueryHandler(
        ICurrentUserService currentUserService,
        ITaskItemRepository taskItemRepository)
    {
        _currentUserService = currentUserService;
        _taskItemRepository = taskItemRepository;
    }

    public async Task<IReadOnlyList<TaskListItemDto>> Handle(
        GetMyTasksQuery request,
        CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetRequiredUserId();
        var taskItems = await _taskItemRepository.ListByUserAsync(userId, request.Status, cancellationToken);
        return taskItems.Select(task => task.ToTaskListItemDto()).ToList();
    }
}
