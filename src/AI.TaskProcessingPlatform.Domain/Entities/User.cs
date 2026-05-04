using System.Text.RegularExpressions;
using AI.TaskProcessingPlatform.Domain.Common;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Enums;
using AI.TaskProcessingPlatform.Domain.Exceptions;
using AI.TaskProcessingPlatform.Domain.ValueObjects;

namespace AI.TaskProcessingPlatform.Domain.Entities;

public class User : AuditableEntity
{
    private static readonly Regex UsernameRegex =
        new("^[a-zA-Z0-9._-]+$", RegexOptions.Compiled);

    public string Username { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public UserRole Role { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime? LastLoginAt { get; private set; }

    private readonly List<RefreshToken> _refreshTokens = new();

    public IReadOnlyCollection<RefreshToken> RefreshTokens => _refreshTokens.AsReadOnly();

    private User()
    {
    }

    public User(
        string username,
        string email,
        string passwordHash,
        UserRole role = UserRole.User)
    {
        Username = NormalizeUsername(username);
        Email = EmailAddress.Create(email).Value;
        PasswordHash = PasswordHashValue.Create(passwordHash).Value;
        Role = role;
        IsActive = true;
    }

    public void ChangePassword(string newPasswordHash)
    {
        PasswordHash = PasswordHashValue.Create(newPasswordHash).Value;
        MarkUpdated();
    }

    public void ChangeRole(UserRole role)
    {
        Role = role;
        MarkUpdated();
    }

    public void RecordLogin()
    {
        LastLoginAt = DateTime.UtcNow;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        RevokeAllRefreshTokens();
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }

    public void UpdateProfile(string username, string email)
    {
        Username = NormalizeUsername(username);
        Email = EmailAddress.Create(email).Value;
        MarkUpdated();
    }

    public void AddRefreshToken(RefreshToken token)
    {
        ArgumentNullException.ThrowIfNull(token);

        if (token.UserId != Id)
        {
            throw new DomainException("Refresh token does not belong to this user.");
        }

        if (_refreshTokens.Any(x => x.Token == token.Token))
        {
            return;
        }

        _refreshTokens.Add(token);
        MarkUpdated();
    }

    public void RevokeRefreshToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return;
        }

        var existingToken = _refreshTokens.FirstOrDefault(x => x.Token == token.Trim());
        if (existingToken is null)
        {
            return;
        }

        existingToken.Revoke();
        MarkUpdated();
    }

    public void RevokeAllRefreshTokens()
    {
        foreach (var refreshToken in _refreshTokens.Where(x => x.IsActive))
        {
            refreshToken.Revoke();
        }

        MarkUpdated();
    }

    private static string NormalizeUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new DomainException("Username is required.");
        }

        var normalized = username.Trim();

        if (normalized.Length < SecurityConstants.MinUsernameLength ||
            normalized.Length > SecurityConstants.MaxUsernameLength)
        {
            throw new DomainException(
                $"Username length must be between {SecurityConstants.MinUsernameLength} and {SecurityConstants.MaxUsernameLength}.");
        }

        if (!UsernameRegex.IsMatch(normalized))
        {
            throw new DomainException("Username contains invalid characters.");
        }

        return normalized;
    }
}
