namespace AI.TaskProcessingPlatform.Application.Interfaces.System;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}
