namespace AI.TaskProcessingPlatform.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}