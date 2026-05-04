using System.ComponentModel.DataAnnotations;
using AI.TaskProcessingPlatform.Domain.Constants;

namespace AI.TaskProcessingPlatform.Infrastructure.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    [Required]
    public string SigningKey { get; init; } = string.Empty;

    [Range(5, 60)]
    public int AccessTokenExpirationMinutes { get; init; } = SecurityConstants.AccessTokenExpirationMinutes;

    public bool RequireHttpsMetadata { get; init; } = true;
}
