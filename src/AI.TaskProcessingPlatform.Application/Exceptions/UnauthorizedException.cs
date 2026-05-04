namespace AI.TaskProcessingPlatform.Application.Exceptions;

public sealed class UnauthorizedException : ApplicationLayerException
{
    public UnauthorizedException()
        : base("Authentication is required to access this resource.")
    {
    }

    public UnauthorizedException(string message)
        : base(message)
    {
    }
}
