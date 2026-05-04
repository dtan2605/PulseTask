using AI.TaskProcessingPlatform.Application.DTOs.Tasks;
using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Application.Services.Security;
using AI.TaskProcessingPlatform.Domain.Entities;
using MediatR;
using ICurrentUserService = AI.TaskProcessingPlatform.Application.Interfaces.Security.ICurrentUserService;

namespace AI.TaskProcessingPlatform.Application.Features.Tasks.CreateTask;

public sealed class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, CreateTaskResponseDto>
{
    private static readonly TimeSpan PendingTaskCacheTtl = TimeSpan.FromMinutes(3);

    private readonly ICurrentUserService _currentUserService;
    private readonly ITaskItemRepository _taskItemRepository;
    private readonly ICacheService _cacheService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTaskCommandHandler(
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

    public async Task<CreateTaskResponseDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetRequiredUserId();

        var taskItem = new TaskItem(userId, request.InputData, request.Type, request.CustomTypeName);
        taskItem.UpdateDefinition(request.InputData, request.Type, request.CustomTypeName, request.StartedAt, request.CompletedAt);
        await _taskItemRepository.AddAsync(taskItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _cacheService.SetAsync(
            CacheKeys.TaskDetails(taskItem.Id, userId),
            taskItem.ToTaskDetailsDto(),
            PendingTaskCacheTtl,
            cancellationToken);

        return new CreateTaskResponseDto(taskItem.Id, taskItem.Status, taskItem.CreatedAt);
    }
}
