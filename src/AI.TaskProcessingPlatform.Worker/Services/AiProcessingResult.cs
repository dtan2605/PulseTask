namespace AI.TaskProcessingPlatform.Worker.Services;

public sealed record AiProcessingResult(
    string OutputData,
    string? ModelName,
    int? TokensUsed);
