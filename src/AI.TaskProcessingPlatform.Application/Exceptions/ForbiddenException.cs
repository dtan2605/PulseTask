namespace AI.TaskProcessingPlatform.Application.Exceptions;

public sealed class ForbiddenException : ApplicationLayerException
{
    public ForbiddenException(string message)
        : base(message)
    {
    }
}
