using AI.TaskProcessingPlatform.Domain.Enums;
using Microsoft.Extensions.Options;

namespace AI.TaskProcessingPlatform.Worker.Services;

public sealed class MockAiTaskProcessor : IAiTaskProcessor
{
    private readonly TaskProcessingOptions _options;
    private readonly ILogger<MockAiTaskProcessor> _logger;

    public MockAiTaskProcessor(
        IOptions<TaskProcessingOptions> options,
        ILogger<MockAiTaskProcessor> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public async Task<AiProcessingResult> ProcessAsync(
        TaskType taskType,
        string? customTypeName,
        string inputData,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputData);

        if (_options.SimulatedLatencyMs > 0)
        {
            await Task.Delay(_options.SimulatedLatencyMs, cancellationToken);
        }

        if (_options.SimulatedFailureRatePercent > 0)
        {
            var roll = Random.Shared.Next(1, 101);
            if (roll <= _options.SimulatedFailureRatePercent)
            {
                throw new InvalidOperationException("Simulated AI processing failure.");
            }
        }

        var normalizedInput = inputData.Trim();
        var output = taskType switch
        {
            TaskType.TextSummarization => BuildSummary(normalizedInput),
            TaskType.SpeechToText => $"[mock-stt] {normalizedInput}",
            TaskType.Translation => $"[mock-translation] {normalizedInput}",
            TaskType.Custom => BuildCustomOutput(customTypeName, normalizedInput),
            _ => throw new InvalidOperationException($"Unsupported task type '{taskType}'.")
        };

        var tokensUsed = Math.Max(1, (normalizedInput.Length + output.Length) / 4);

        _logger.LogInformation(
            "Mock AI processed task type {TaskType}. Input length: {InputLength}, output length: {OutputLength}.",
            taskType,
            normalizedInput.Length,
            output.Length);

        return new AiProcessingResult(output, "mock-ai-v1", tokensUsed);
    }

    private static string BuildSummary(string input)
    {
        var words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0)
        {
            return "[mock-summary] Empty input.";
        }

        var selectedWords = words.Take(40);
        return $"[mock-summary] {string.Join(' ', selectedWords)}";
    }

    private static string BuildCustomOutput(string? customTypeName, string input)
    {
        var label = string.IsNullOrWhiteSpace(customTypeName) ? "custom-task" : customTypeName.Trim();
        return $"[mock-{label}] {input}";
    }
}
