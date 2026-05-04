using AI.TaskProcessingPlatform.Domain.Common;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Enums;
using AI.TaskProcessingPlatform.Domain.Events;
using AI.TaskProcessingPlatform.Domain.Exceptions;
using AI.TaskProcessingPlatform.Domain.ValueObjects;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Domain.Entities;

public class TaskItem : AuditableEntity
{
    public Guid UserId { get; private set; }

    public string InputData { get; private set; } = string.Empty;

    public string? OutputData { get; private set; }

    public string? FailureReason { get; private set; }

    public DomainTaskStatus Status { get; private set; }

    public TaskType Type { get; private set; }

    public string? CustomTypeName { get; private set; }

    public DateTime? StartedAt { get; private set; }

    public DateTime? CompletedAt { get; private set; }

    public TaskResult? Result { get; private set; }

    private TaskItem()
    {
    }

    public TaskItem(Guid userId, string inputData, TaskType type, string? customTypeName = null)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("Task must belong to a valid user.");
        }

        UserId = userId;
        InputData = TaskPayload.Create(inputData).Value;
        Type = type;
        CustomTypeName = NormalizeCustomTypeName(type, customTypeName);
        Status = DomainTaskStatus.Pending;

        AddDomainEvent(new TaskCreatedEvent(Id));
    }

    public void MarkProcessing()
    {
        if (Status != DomainTaskStatus.Pending)
        {
            throw new InvalidTaskStateException(Status, "start processing");
        }

        Status = DomainTaskStatus.Processing;
        StartedAt = DateTime.UtcNow;
        FailureReason = null;
        MarkUpdated();
    }

    public void MarkCompleted(
        string output,
        string? modelName = null,
        int? tokensUsed = null,
        long? processingTimeMs = null)
    {
        if (Status != DomainTaskStatus.Processing)
        {
            throw new InvalidTaskStateException(Status, "complete task");
        }

        var normalizedOutput = NormalizeOutput(output);

        OutputData = normalizedOutput;
        Status = DomainTaskStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        FailureReason = null;
        Result = new TaskResult(Id, normalizedOutput, modelName, tokensUsed, processingTimeMs);

        AddDomainEvent(new TaskCompletedEvent(Id));
        MarkUpdated();
    }

    public void MarkFailed(string reason)
    {
        if (Status == DomainTaskStatus.Completed)
        {
            throw new InvalidTaskStateException(Status, "fail task");
        }

        if (Status == DomainTaskStatus.Failed)
        {
            return;
        }

        var normalizedReason = NormalizeFailureReason(reason);

        FailureReason = normalizedReason;
        Status = DomainTaskStatus.Failed;
        CompletedAt = DateTime.UtcNow;

        AddDomainEvent(new TaskFailedEvent(Id, normalizedReason));
        MarkUpdated();
    }

    public void ResetForRetry()
    {
        if (Status != DomainTaskStatus.Failed)
        {
            throw new InvalidTaskStateException(Status, "retry task");
        }

        Status = DomainTaskStatus.Pending;
        OutputData = null;
        FailureReason = null;
        StartedAt = null;
        CompletedAt = null;
        Result = null;
        MarkUpdated();
    }

    public void UpdateDefinition(
        string inputData,
        TaskType type,
        string? customTypeName,
        DateTime? startedAt,
        DateTime? completedAt)
    {
        InputData = TaskPayload.Create(inputData).Value;
        Type = type;
        CustomTypeName = NormalizeCustomTypeName(type, customTypeName);

        if (Status == DomainTaskStatus.Processing)
        {
            // Allow edits while the task is active, but preserve the current processing state.
            MarkUpdated();
            return;
        }

        if (Status == DomainTaskStatus.Completed || Status == DomainTaskStatus.Failed)
        {
            Status = DomainTaskStatus.Pending;
        }

        OutputData = null;
        FailureReason = null;
        Result = null;
        StartedAt = startedAt;
        CompletedAt = completedAt;
        MarkUpdated();
    }

    private static string NormalizeOutput(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            throw new DomainException("Task output is required.");
        }

        var normalized = output.Trim();
        if (normalized.Length > TaskConstants.MaxTaskOutputLength)
        {
            throw new DomainException($"Task output exceeds max length {TaskConstants.MaxTaskOutputLength}.");
        }

        return normalized;
    }

    private static string NormalizeFailureReason(string reason)
    {
        if (string.IsNullOrWhiteSpace(reason))
        {
            throw new DomainException("Failure reason is required.");
        }

        var normalized = reason.Trim();
        if (normalized.Length > TaskConstants.MaxFailureReasonLength)
        {
            throw new DomainException(
                $"Failure reason exceeds max length {TaskConstants.MaxFailureReasonLength}.");
        }

        return normalized;
    }

    private static string? NormalizeCustomTypeName(TaskType type, string? customTypeName)
    {
        if (type != TaskType.Custom)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(customTypeName))
        {
            throw new DomainException("Custom task type name is required.");
        }

        var normalized = customTypeName.Trim();
        if (normalized.Length > TaskConstants.MaxCustomTaskTypeNameLength)
        {
            throw new DomainException(
                $"Custom task type name exceeds max length {TaskConstants.MaxCustomTaskTypeNameLength}.");
        }

        return normalized;
    }
}
