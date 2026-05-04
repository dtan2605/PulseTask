namespace AI.TaskProcessingPlatform.Worker.Services;

public sealed class OllamaOptions
{
    public const string SectionName = "Ollama";

    public string BaseUrl { get; init; } = "http://ollama:11434/";

    public string Model { get; init; } = "qwen2.5:7b-instruct";
}
