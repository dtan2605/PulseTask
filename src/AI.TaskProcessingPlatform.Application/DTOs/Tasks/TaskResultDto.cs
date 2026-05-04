namespace AI.TaskProcessingPlatform.Application.DTOs.Tasks;

public sealed record TaskResultDto(
    string OutputData,
    string? ModelName,
    int? TokensUsed,
    long? ProcessingTimeMs);
