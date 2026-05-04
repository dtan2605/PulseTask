using AI.TaskProcessingPlatform.Domain.Common;
using AI.TaskProcessingPlatform.Domain.Constants;
using AI.TaskProcessingPlatform.Domain.Exceptions;

namespace AI.TaskProcessingPlatform.Domain.ValueObjects;

public sealed class PasswordHashValue : ValueObject
{
    public string Value { get; }

    private PasswordHashValue(string value)
    {
        Value = value;
    }

    public static PasswordHashValue Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException("Password hash is required.");
        }

        var normalized = value.Trim();
        if (normalized.Length < SecurityConstants.MinPasswordLength)
        {
            throw new DomainException(
                $"Password hash length must be at least {SecurityConstants.MinPasswordLength}.");
        }

        if (normalized.Length > 512)
        {
            throw new DomainException("Password hash is too long.");
        }

        return new PasswordHashValue(normalized);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
