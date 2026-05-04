namespace AI.TaskProcessingPlatform.Domain.Constants;

public static class TaskConstants
{
    // Task input/output limits.
    public const int MaxTaskInputLength = 10_000;
    public const int MaxTaskOutputLength = 50_000;
    public const int MaxFailureReasonLength = 1_000;
    public const int MaxCustomTaskTypeNameLength = 100;

    // Rate limiting settings.
    public const int MaxTasksPerMinutePerUser = 10;
}
