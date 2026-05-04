namespace AI.TaskProcessingPlatform.Domain.Enums;

public enum TaskStatus
{
    Pending = 1,
    Processing = 2,
    InProgress = Processing,
    Completed = 3,
    Failed = 4
}
