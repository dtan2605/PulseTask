using AI.TaskProcessingPlatform.Application.DTOs.Users;
using AI.TaskProcessingPlatform.Application.Exceptions;
using AI.TaskProcessingPlatform.Application.Interfaces.Caching;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Services;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Application.Services.Security;
using MediatR;
using ICurrentUserService = AI.TaskProcessingPlatform.Application.Interfaces.Security.ICurrentUserService;

namespace AI.TaskProcessingPlatform.Application.Features.Users.GetMyProfile;

public sealed class GetMyProfileQueryHandler : IRequestHandler<GetMyProfileQuery, UserProfileDto>
{
    private static readonly TimeSpan ProfileCacheTtl = TimeSpan.FromMinutes(10);

    private readonly ICurrentUserService _currentUserService;
    private readonly IUserRepository _userRepository;
    private readonly ICacheService _cacheService;

    public GetMyProfileQueryHandler(
        ICurrentUserService currentUserService,
        IUserRepository userRepository,
        ICacheService cacheService)
    {
        _currentUserService = currentUserService;
        _userRepository = userRepository;
        _cacheService = cacheService;
    }

    public async Task<UserProfileDto> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.GetRequiredUserId();
        var cacheKey = CacheKeys.UserProfile(userId);

        var cachedProfile = await _cacheService.GetAsync<UserProfileDto>(cacheKey, cancellationToken);
        if (cachedProfile is not null)
        {
            return cachedProfile;
        }

        var user = await _userRepository.GetByIdAsync(userId, cancellationToken);
        if (user is null)
        {
            throw new NotFoundException("User", userId.ToString());
        }

        var dto = user.ToUserProfileDto();
        await _cacheService.SetAsync(cacheKey, dto, ProfileCacheTtl, cancellationToken);

        return dto;
    }
}
