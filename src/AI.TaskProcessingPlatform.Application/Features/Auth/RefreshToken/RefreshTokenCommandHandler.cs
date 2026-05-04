using AI.TaskProcessingPlatform.Application.DTOs.Auth;
using AI.TaskProcessingPlatform.Application.Exceptions;
using AI.TaskProcessingPlatform.Application.Interfaces.Authentication;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Interfaces.System;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Entities;
using MediatR;
using DomainRefreshToken = AI.TaskProcessingPlatform.Domain.Entities.RefreshToken;

namespace AI.TaskProcessingPlatform.Application.Features.Auth.RefreshToken;

public sealed class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RefreshTokenCommandHandler(
        IUserRepository userRepository,
        ITokenService tokenService,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AuthResponseDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var refreshTokenValue = request.RefreshToken.Trim();
        var user = await _userRepository.GetByRefreshTokenAsync(refreshTokenValue, cancellationToken);

        if (user is null || !user.IsActive)
        {
            throw new UnauthorizedException();
        }

        var storedToken = user.RefreshTokens.FirstOrDefault(token => token.Token == refreshTokenValue);
        if (storedToken is null || !storedToken.IsActive)
        {
            throw new UnauthorizedException();
        }

        storedToken.Revoke();

        var issuedAtUtc = _dateTimeProvider.UtcNow;
        var accessTokenExpiresAt = issuedAtUtc.AddMinutes(SecurityConstants.AccessTokenExpirationMinutes);
        var refreshTokenExpiresAt = issuedAtUtc.AddDays(SecurityConstants.RefreshTokenExpirationDays);

        var newRefreshTokenValue = _tokenService.GenerateRefreshToken();
        var newRefreshToken = new DomainRefreshToken(user.Id, newRefreshTokenValue, refreshTokenExpiresAt);
        user.AddRefreshToken(newRefreshToken);

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenService.GenerateAccessToken(user);

        return new AuthResponseDto(
            accessToken,
            newRefreshTokenValue,
            accessTokenExpiresAt,
            refreshTokenExpiresAt,
            user.ToUserProfileDto());
    }
}
