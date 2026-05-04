namespace AI.TaskProcessingPlatform.Application.Exceptions;

public sealed class NotFoundException : ApplicationLayerException
{
    public NotFoundException(string resourceName, string key)
        : base($"{resourceName} with key '{key}' was not found.")
    {
    }
}
