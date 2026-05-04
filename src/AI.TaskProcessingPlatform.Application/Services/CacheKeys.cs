namespace AI.TaskProcessingPlatform.Application.Services;

public static class CacheKeys
{
    public static string UserProfile(Guid userId) => $"users:profile:{userId}";

    public static string TaskDetails(Guid taskId, Guid userId) => $"tasks:details:{taskId}:user:{userId}";
}
