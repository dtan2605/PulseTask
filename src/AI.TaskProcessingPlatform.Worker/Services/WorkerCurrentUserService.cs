using AI.TaskProcessingPlatform.Application.Interfaces.Security;

namespace AI.TaskProcessingPlatform.Worker.Services;

public sealed class WorkerCurrentUserService : ICurrentUserService
{
    public Guid? UserId => null;

    public string? Role => null;

    public bool IsAuthenticated => false;
}
