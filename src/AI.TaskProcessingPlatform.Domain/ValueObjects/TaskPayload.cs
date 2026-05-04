using AI.TaskProcessingPlatform.Domain.Common;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Exceptions;

namespace AI.TaskProcessingPlatform.Domain.ValueObjects;

public sealed class TaskPayload : ValueObject
{
    public string Value { get; }

    private TaskPayload(string value)
    {
        Value = value;
    }

    public static TaskPayload Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Task input data is required.");
        }

        var normalized = value.Trim();
        if (normalized.Length > TaskConstants.MaxTaskInputLength)
        {
            throw new DomainException($"Task input exceeds max length {TaskConstants.MaxTaskInputLength}.");
        }

        return new TaskPayload(normalized);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
