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

namespace AI.TaskProcessingPlatform.Application.Features.Auth.Login;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        IUnitOfWork unitOfWork,
        IDateTimeProvider dateTimeProvider)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<AuthResponseDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var loginValue = request.UsernameOrEmail.Trim();
        var user = loginValue.Contains('@')
            ? await _userRepository.GetByEmailAsync(loginValue.ToLowerInvariant(), cancellationToken)
            : await _userRepository.GetByUsernameAsync(loginValue, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedException("Invalid username/email or password.");
        }

        if (!user.IsActive)
        {
            throw new ForbiddenException("User account is deactivated.");
        }

        var isValidPassword = _passwordHasher.VerifyPassword(user.PasswordHash, request.Password);
        if (!isValidPassword)
        {
            throw new UnauthorizedException("Invalid username/email or password.");
        }

        user.RecordLogin();
        user.RevokeAllRefreshTokens();

        var issuedAtUtc = _dateTimeProvider.UtcNow;
        var accessTokenExpiresAt = issuedAtUtc.AddMinutes(SecurityConstants.AccessTokenExpirationMinutes);
        var refreshTokenExpiresAt = issuedAtUtc.AddDays(SecurityConstants.RefreshTokenExpirationDays);

        var refreshTokenValue = _tokenService.GenerateRefreshToken();
        var refreshToken = new DomainRefreshToken(user.Id, refreshTokenValue, refreshTokenExpiresAt);
        user.AddRefreshToken(refreshToken);

        _userRepository.Update(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var accessToken = _tokenService.GenerateAccessToken(user);

        return new AuthResponseDto(
            accessToken,
            refreshTokenValue,
            accessTokenExpiresAt,
            refreshTokenExpiresAt,
            user.ToUserProfileDto());
    }
}
