using AI.TaskProcessingPlatform.Domain.Enums;
using DomainTaskStatus = AI.TaskProcessingPlatform.Domain.Enums.TaskStatus;

namespace AI.TaskProcessingPlatform.Domain.Exceptions;

public class InvalidTaskStateException : DomainException
{
    public InvalidTaskStateException(DomainTaskStatus currentStatus, string action)
        : base($"Cannot {action} when task status is '{currentStatus}'.")
    {
        CurrentStatus = currentStatus;
        Action = action;
    }

    public DomainTaskStatus CurrentStatus { get; }

    public string Action { get; }
}
