using AI.TaskProcessingPlatform.Application.Interfaces.System;

namespace AI.TaskProcessingPlatform.Application.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
