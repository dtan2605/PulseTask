using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Application.Exceptions;
using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Application.Services.Security;
using MediatR;
using ICurrentUserService = AI.TaskProcessingPlatform.Application.Interfaces.Security.ICurrentUserService;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.UpdateTask;

public sealed class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskDetailsDto>
{
    private static readonly TimeSpan PendingTaskCacheTtl = TimeSpan.FromMinutes(3);

    private readonly ICurrentUserService _currentUserService;
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTaskCommandHandler(
        ICurrentUserService currentUserService,
        ITaskItemRepository taskItemRepository,
        ICacheService cacheService,
        IUnitOfWork unitOfWork)
    {
        _currentUserService = currentUserService;
        _taskItemRepository = taskItemRepository;
        _cacheService = cacheService;
        _unitOfWork = unitOfWork;
    }

    public async Task<TaskDetailsDto> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetRequiredUserId();
        var taskItem = await _taskItemRepository.GetByIdForUserForUpdateAsync(request.TaskId, userId, cancellationToken);
        if (taskItem is null)
        {
            throw new NotFoundException("Task", request.TaskId.ToString());
        }

        taskItem.UpdateDefinition(request.InputData, request.Type, request.CustomTypeName, request.StartedAt, request.CompletedAt);
        _taskItemRepository.Update(taskItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = taskItem.ToTaskDetailsDto();
        await _cacheService.SetAsync(CacheKeys.TaskDetails(taskItem.Id, userId), dto, PendingTaskCacheTtl, cancellationToken);
        return dto;
    }
}
