using AI.TaskProcessingPlatform.Domain.Common;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Exceptions;

namespace AI.TaskProcessingPlatform.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }

    public string Token { get; private set; } = string.Empty;

    public DateTime ExpiresAt { get; private set; }

    public DateTime? RevokedAt { get; private set; }

    public bool IsRevoked => RevokedAt.HasValue;

    public bool HasExpired => DateTime.UtcNow >= ExpiresAt;

    public bool IsActive => !IsRevoked && !HasExpired;

    private RefreshToken()
    {
    }

    public RefreshToken(Guid userId, string token, DateTime expiresAt)
    {
        if (userId == Guid.Empty)
        {
            throw new DomainException("Refresh token must belong to a valid user.");
        }

        if (string.IsNullOrWhiteSpace(token))
        {
            throw new DomainException("Refresh token value is required.");
        }

        var normalizedToken = token.Trim();

        if (normalizedToken.Length != SecurityConstants.RefreshTokenLength)
        {
            throw new DomainException(
                $"Refresh token length must be exactly {SecurityConstants.RefreshTokenLength} characters.");
        }

        if (expiresAt <= DateTime.UtcNow)
        {
            throw new DomainException("Refresh token expiration must be in the future.");
        }

        UserId = userId;
        Token = normalizedToken;
        ExpiresAt = expiresAt;
    }

    public void Revoke(DateTime? revokedAt = null)
    {
        if (IsRevoked)
        {
            return;
        }

        RevokedAt = revokedAt ?? DateTime.UtcNow;
    }

    public bool IsExpired()
    {
        return HasExpired;
    }
}
