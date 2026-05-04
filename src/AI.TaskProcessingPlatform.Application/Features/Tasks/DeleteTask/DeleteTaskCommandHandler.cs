using AI.TaskProcessingPlatform.Application.Exceptions;
using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Application.Services.Security;
using MediatR;
using ICurrentUserService = AI.TaskProcessingPlatform.Application.Interfaces.Security.ICurrentUserService;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.DeleteTask;

public sealed class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskCommandHandler(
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

    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetRequiredUserId();
        var taskItem = await _taskItemRepository.GetByIdForUserForUpdateAsync(request.TaskId, userId, cancellationToken);
        if (taskItem is null)
        {
            throw new NotFoundException("Task", request.TaskId.ToString());
        }

        if (taskItem.Status == DomainTaskStatus.Processing)
        {
            throw new ConflictException("Task is currently processing and cannot be deleted.");
        }

        _taskItemRepository.Remove(taskItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _cacheService.RemoveAsync(CacheKeys.TaskDetails(taskItem.Id, userId), cancellationToken);
    }
}
