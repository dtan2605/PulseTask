using AI.TaskProcessingPlatform.Application.Interfaces.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AI.TaskProcessingPlatform.Infrastructure.Authentication;

public sealed class IdentityPasswordHasher : IPasswordHasher
{
    private static readonly object HashingUser = new();

    private readonly PasswordHasher<object> _passwordHasher;

    public IdentityPasswordHasher()
    {
        var hasherOptions = Options.Create(new PasswordHasherOptions
        {
            CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3,
            IterationCount = 150_000
        });

        _passwordHasher = new PasswordHasher<object>(hasherOptions);
    }

    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password cannot be empty.", nameof(password));
        }

        return _passwordHasher.HashPassword(HashingUser, password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        if (string.IsNullOrWhiteSpace(hashedPassword) || string.IsNullOrWhiteSpace(providedPassword))
        {
            return false;
        }

        var result = _passwordHasher.VerifyHashedPassword(HashingUser, hashedPassword, providedPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
