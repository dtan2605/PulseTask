namespace AI.TaskProcessingPlatform.Application.Interfaces.Security;

public interface ICurrentUserService
{
    Guid? UserId { get; }

    string? Role { get; }

    bool IsAuthenticated { get; }
}
