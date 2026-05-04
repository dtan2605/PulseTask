using AI.TaskProcessingPlatform.Domain.Common;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Exceptions;

namespace AI.TaskProcessingPlatform.Domain.Entities;

public class TaskResult : AuditableEntity
{
    public Guid TaskItemId { get; private set; }

    public string OutputData { get; private set; } = string.Empty;

    public string? ModelName { get; private set; }

    public int? TokensUsed { get; private set; }

    public long? ProcessingTimeMs { get; private set; }

    private TaskResult()
    {
    }

    public TaskResult(
        Guid taskItemId,
        string outputData,
        string? modelName = null,
        int? tokensUsed = null,
        long? processingTimeMs = null)
    {
        if (taskItemId == Guid.Empty)
        {
            throw new DomainException("Task result must belong to a valid task.");
        }

        TaskItemId = taskItemId;
        SetOutputData(outputData);
        SetMetadata(modelName, tokensUsed, processingTimeMs);
    }

    public void Update(
        string outputData,
        string? modelName = null,
        int? tokensUsed = null,
        long? processingTimeMs = null)
    {
        SetOutputData(outputData);
        SetMetadata(modelName, tokensUsed, processingTimeMs);
        MarkUpdated();
    }

    private void SetOutputData(string outputData)
    {
        if (string.IsNullOrWhiteSpace(outputData))
        {
            throw new DomainException("Task result output is required.");
        }

        var normalizedOutput = outputData.Trim();
        if (normalizedOutput.Length > TaskConstants.MaxTaskOutputLength)
        {
            throw new DomainException($"Task output exceeds max length {TaskConstants.MaxTaskOutputLength}.");
        }

        OutputData = normalizedOutput;
    }

    private void SetMetadata(string? modelName, int? tokensUsed, long? processingTimeMs)
    {
        ModelName = string.IsNullOrWhiteSpace(modelName) ? null : modelName.Trim();

        if (tokensUsed.HasValue && tokensUsed < 0)
        {
            throw new DomainException("Tokens used cannot be negative.");
        }

        if (processingTimeMs.HasValue && processingTimeMs < 0)
        {
            throw new DomainException("Processing time cannot be negative.");
        }

        TokensUsed = tokensUsed;
        ProcessingTimeMs = processingTimeMs;
    }
}
