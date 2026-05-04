namespace AI.TaskProcessingPlatform.Domain.Constants;

public static class SecurityConstants
{
    // Username policy.
    public const int MinUsernameLength = 3;
    public const int MaxUsernameLength = 50;

    // Password policy.
    public const int MinPasswordLength = 8;
    public const int MaxPasswordLength = 40;

    // Password complexity requirements.
    public const bool RequireUppercase = true;
    public const bool RequireLowercase = true;
    public const bool RequireDigit = true;
    public const bool RequireSpecialCharacter = true;

    // Account lockout settings.
    public const int MaxFailedLoginAttempts = 5;
    public const int AccountLockoutDurationMinutes = 15;

    // Token settings.
    public const int AccessTokenExpirationMinutes = 15;
    public const int RefreshTokenExpirationDays = 7;
    public const int RefreshTokenLength = 64;

    [Obsolete("Use RefreshTokenLength instead.")]
    public const int RefreshTokenLenght = RefreshTokenLength;
}
