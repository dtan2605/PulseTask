namespace AI.TaskProcessingPlatform.Application.Exceptions;

public sealed class ConflictException : ApplicationLayerException
{
    public ConflictException(string message)
        : base(message)
    {
    }
}
