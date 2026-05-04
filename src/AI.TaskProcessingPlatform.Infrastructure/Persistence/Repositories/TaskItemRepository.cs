using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Domain.Entities;
using AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Infrastructure.Persistence.Repositories;

public class TaskItemRepository : ITaskItemRepository
{
    private readonly AppDbContext _dbContext;

    public TaskItemRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TaskItem?> GetByIdAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        return await _dbContext.TaskItems
            .Include(x => x.Result)
            .FirstOrDefaultAsync(x => x.Id == taskId, cancellationToken);
    }

    public async Task<TaskItem?> GetByIdForUserAsync(
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TaskItems
            .AsNoTracking()
            .Include(x => x.Result)
            .FirstOrDefaultAsync(x => x.Id == taskId && x.UserId == userId, cancellationToken);
    }

    public async Task<TaskItem?> GetByIdForUserForUpdateAsync(
        Guid taskId,
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TaskItems
            .Include(x => x.Result)
            .FirstOrDefaultAsync(x => x.Id == taskId && x.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<TaskItem>> ListByUserAsync(
        Guid userId,
        DomainTaskStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.TaskItems
            .AsNoTracking()
            .Include(x => x.Result)
            .Where(x => x.UserId == userId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default)
    {
        await _dbContext.TaskItems.AddAsync(taskItem, cancellationToken);
    }

    public void Remove(TaskItem taskItem)
    {
        _dbContext.TaskItems.Remove(taskItem);
    }

    public void Update(TaskItem taskItem)
    {
        var entry = _dbContext.Entry(taskItem);
        if (entry.State == EntityState.Detached)
        {
            _dbContext.TaskItems.Attach(taskItem);
            entry = _dbContext.Entry(taskItem);
        }

        if (taskItem.Result is null)
        {
            return;
        }

        var resultEntry = _dbContext.Entry(taskItem.Result);
        var resultExists = _dbContext.TaskResults
            .AsNoTracking()
            .Any(x => x.Id == taskItem.Result.Id);

        if (!resultExists)
        {
            resultEntry.State = EntityState.Added;
            return;
        }

        if (resultEntry.State == EntityState.Detached)
        {
            _dbContext.TaskResults.Attach(taskItem.Result);
            resultEntry = _dbContext.Entry(taskItem.Result);
        }

        resultEntry.State = EntityState.Modified;
    }
}
