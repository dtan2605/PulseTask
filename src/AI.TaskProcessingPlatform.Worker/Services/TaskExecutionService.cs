using System.Diagnostics;
using AI.TaskProcessingPlatform.Application.DTOs.Messaging;
using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Entities;
using AI.TaskProcessingPlatform.Domain.Enums;
using AI.TaskProcessingPlatform.Domain.Exceptions;
using AI.TaskProcessingPlatform.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Worker.Services;

public sealed class TaskExecutionService : ITaskExecutionService
{
    private static readonly TimeSpan CompletedCacheTtl = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan FailedCacheTtl = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan ProcessingCacheTtl = TimeSpan.FromMinutes(2);

    private readonly AppDbContext _dbContext;
    private readonly IAiTaskProcessor _aiTaskProcessor;
    private readonly ICacheService _cacheService;
    private readonly TaskProcessingOptions _processingOptions;
    private readonly ILogger<TaskExecutionService> _logger;

    public TaskExecutionService(
        AppDbContext dbContext,
        IAiTaskProcessor aiTaskProcessor,
        ICacheService cacheService,
        IOptions<TaskProcessingOptions> processingOptions,
        ILogger<TaskExecutionService> logger)
    {
        _dbContext = dbContext;
        _aiTaskProcessor = aiTaskProcessor;
        _cacheService = cacheService;
        _processingOptions = processingOptions.Value;
        _logger = logger;
    }

    public async Task ExecuteAsync(TaskCreatedMessageDto message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(message);

        var taskItem = await _dbContext.TaskItems
            .Include(task => task.Result)
            .FirstOrDefaultAsync(task => task.Id == message.TaskId, cancellationToken);

        if (taskItem is null)
        {
            _logger.LogWarning("Task {TaskId} was not found. Message ignored.", message.TaskId);
            return;
        }

        if (taskItem.UserId != message.UserId)
        {
            _logger.LogError(
                "Task message mismatch detected. Task {TaskId} owner is {ActualUserId} but message user is {MessageUserId}.",
                taskItem.Id,
                taskItem.UserId,
                message.UserId);
            return;
        }

        if (taskItem.Status is DomainTaskStatus.Completed or DomainTaskStatus.Failed)
        {
            _logger.LogInformation(
                "Task {TaskId} already in terminal state {Status}. Skipping execution.",
                taskItem.Id,
                taskItem.Status);

            await UpdateTaskCacheAsync(taskItem, cancellationToken);
            return;
        }

        if (taskItem.Status == DomainTaskStatus.Pending)
        {
            taskItem.MarkProcessing();
            await _dbContext.SaveChangesAsync(cancellationToken);
            await UpdateTaskCacheAsync(taskItem, cancellationToken);
        }

        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(TimeSpan.FromSeconds(_processingOptions.ProcessingTimeoutSeconds));

            var aiResult = await _aiTaskProcessor.ProcessAsync(
                message.TaskType,
                message.CustomTypeName,
                message.InputData,
                timeoutCts.Token);

            stopwatch.Stop();

            taskItem.MarkCompleted(
                aiResult.OutputData,
                aiResult.ModelName,
                aiResult.TokensUsed,
                stopwatch.ElapsedMilliseconds);

            await _dbContext.SaveChangesAsync(cancellationToken);
            await UpdateTaskCacheAsync(taskItem, cancellationToken);

            _logger.LogInformation(
                "Task {TaskId} completed successfully in {ElapsedMs} ms.",
                taskItem.Id,
                stopwatch.ElapsedMilliseconds);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            stopwatch.Stop();

            await MarkAsFailedAsync(
                taskItem,
                $"Task processing timed out after {_processingOptions.ProcessingTimeoutSeconds} seconds.",
                cancellationToken);
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(ex, "Task {TaskId} failed during processing.", taskItem.Id);

            await MarkAsFailedAsync(
                taskItem,
                ex.Message,
                cancellationToken);
        }
    }

    private async Task MarkAsFailedAsync(TaskItem taskItem, string reason, CancellationToken cancellationToken)
    {
        try
        {
            taskItem.MarkFailed(NormalizeFailureReason(reason));
            await _dbContext.SaveChangesAsync(cancellationToken);
            await UpdateTaskCacheAsync(taskItem, cancellationToken);
        }
        catch (InvalidTaskStateException ex)
        {
            _logger.LogWarning(
                ex,
                "Unable to mark task {TaskId} as failed because of invalid state transition.",
                taskItem.Id);
        }
    }

    private async Task UpdateTaskCacheAsync(TaskItem taskItem, CancellationToken cancellationToken)
    {
        var cacheKey = CacheKeys.TaskDetails(taskItem.Id, taskItem.UserId);
        var dto = taskItem.ToTaskDetailsDto();

        var ttl = taskItem.Status switch
        {
            DomainTaskStatus.Completed => CompletedCacheTtl,
            DomainTaskStatus.Failed => FailedCacheTtl,
            _ => ProcessingCacheTtl
        };

        await _cacheService.SetAsync(cacheKey, dto, ttl, cancellationToken);
    }

    private static string NormalizeFailureReason(string reason)
    {
        var fallback = "Task processing failed due to an internal error.";

        if (string.IsNullOrWhiteSpace(reason))
        {
            return fallback;
        }

        var sanitized = reason.Trim();
        if (sanitized.Length > TaskConstants.MaxFailureReasonLength)
        {
            sanitized = sanitized[..TaskConstants.MaxFailureReasonLength];
        }

        return sanitized;
    }
}
