using AI.TaskProcessingPlatform.Application.DTOs.Auth;
using AI.TaskProcessingPlatform.Application.Exceptions;
using AI.TaskProcessingPlatform.Application.Interfaces.Authentication;
using AI.TaskProcessingPlatform.Application.Interfaces.Persistence;
using AI.TaskProcessingPlatform.Application.Interfaces.System;
using AI.TaskProcessingPlatform.Application.Services.Mappings;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Entities;
using AI.TaskProcessingPlatform.Domain.Enums;
using MediatR;
using DomainRefreshToken = AI.TaskProcessingPlatform.Domain.Entities.RefreshToken;

namespace AI.TaskProcessingPlatform.Application.Features.Auth.Register;

public sealed class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDateTimeProvider _dateTimeProvider;

    public RegisterCommandHandler(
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

    public async Task<AuthResponseDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedUsername = request.Username.Trim();
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        var existingByUsername = await _userRepository.GetByUsernameAsync(normalizedUsername, cancellationToken);
        if (existingByUsername is not null)
        {
            throw new ConflictException($"Username '{normalizedUsername}' already exists.");
        }

        var existingByEmail = await _userRepository.GetByEmailAsync(normalizedEmail, cancellationToken);
        if (existingByEmail is not null)
        {
            throw new ConflictException($"Email '{normalizedEmail}' already exists.");
        }

        var hashedPassword = _passwordHasher.HashPassword(request.Password);
        var user = new User(normalizedUsername, normalizedEmail, hashedPassword, UserRole.User);

        var issuedAtUtc = _dateTimeProvider.UtcNow;
        var accessTokenExpiresAt = issuedAtUtc.AddMinutes(SecurityConstants.AccessTokenExpirationMinutes);
        var refreshTokenExpiresAt = issuedAtUtc.AddDays(SecurityConstants.RefreshTokenExpirationDays);

        var refreshTokenValue = _tokenService.GenerateRefreshToken();
        var refreshToken = new DomainRefreshToken(user.Id, refreshTokenValue, refreshTokenExpiresAt);
        user.AddRefreshToken(refreshToken);

        await _userRepository.AddAsync(user, cancellationToken);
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
