using AI.TaskProcessingPlatform.Domain.Entities;

namespace AI.TaskProcessingPlatform.Application.Interfaces.Authentication;

public interface ITokenService
{
    string GenerateAccessToken(User user);

    string GenerateRefreshToken();
}
