using AI.TaskProcessingPlatform.Domain.Entities;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Application.Interfaces.Persistence;

public interface ITaskItemRepository
{
    Task<TaskItem?> GetByIdAsync(Guid taskId, CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdForUserAsync(
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdForUserForUpdateAsync(
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TaskItem>> ListByUserAsync(
        Guid userId,
        DomainTaskStatus? status = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default);

    void Remove(TaskItem taskItem);

    void Update(TaskItem taskItem);
}
