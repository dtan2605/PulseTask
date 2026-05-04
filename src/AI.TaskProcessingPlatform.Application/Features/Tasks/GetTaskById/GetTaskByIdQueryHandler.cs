using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Application.Exceptions;
using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Application.Services.Security;
using AI.TaskProcessingPlatform.Domain.Enums;
using MediatR;
using ICurrentUserService = AI.TaskProcessingPlatform.Application.Interfaces.Security.ICurrentUserService;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.GetTaskById;

public sealed class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, TaskDetailsDto>
{
    private static readonly TimeSpan CompletedTaskCacheTtl = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan WorkingTaskCacheTtl = TimeSpan.FromMinutes(2);

    private readonly ICurrentUserService _currentUserService;
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly ICacheService _cacheService;

    public GetTaskByIdQueryHandler(
        ICurrentUserService currentUserService,
        ITaskItemRepository taskItemRepository,
        ICacheService cacheService)
    {
        _currentUserService = currentUserService;
        _taskItemRepository = taskItemRepository;
        _cacheService = cacheService;
    }

    public async Task<TaskDetailsDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetRequiredUserId();
        var cacheKey = CacheKeys.TaskDetails(request.TaskId, userId);

        var cachedTask = await _cacheService.GetAsync<TaskDetailsDto>(cacheKey, cancellationToken);
        if (cachedTask is not null)
        {
            return cachedTask;
        }

        var taskItem = await _taskItemRepository.GetByIdForUserAsync(request.TaskId, userId, cancellationToken);
        if (taskItem is null)
        {
            throw new NotFoundException("Task", request.TaskId.ToString());
        }

        var dto = taskItem.ToTaskDetailsDto();
        var ttl = dto.Status == DomainTaskStatus.Completed || dto.Status == DomainTaskStatus.Failed
            ? CompletedTaskCacheTtl
            : WorkingTaskCacheTtl;

        await _cacheService.SetAsync(cacheKey, dto, ttl, cancellationToken);
        return dto;
    }
}
