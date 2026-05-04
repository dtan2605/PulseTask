using AI.TaskProcessingPlatform.Application.Exceptions;
using AI.TaskProcessingPlatform.Application.Interfaces.Security;

namespace AI.TaskProcessingPlatform.Application.Services.Security;

public static class CurrentUserServiceExtensions
{
    public static Guid GetRequiredUserId(this ICurrentUserService currentUserService)
    {
        if (!currentUserService.IsAuthenticated ||
            !currentUserService.UserId.HasValue ||
            currentUserService.UserId.Value == Guid.Empty)
        {
            throw new UnauthorizedException();
        }

        return currentUserService.UserId.Value;
    }
}
