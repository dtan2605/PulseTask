using System.Net.Http.Json;
using System.Text.Json.Serialization;
using AI.TaskProcessingPlatform.Domain.Enums;
using Microsoft.Extensions.Options;

namespace AI.TaskProcessingPlatform.Worker.Services;

public sealed class OllamaTaskProcessor : IAiTaskProcessor
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;
    private readonly MockAiTaskProcessor _fallbackProcessor;
    private readonly ILogger<OllamaTaskProcessor> _logger;

    public OllamaTaskProcessor(
        HttpClient httpClient,
        IOptions<OllamaOptions> options,
        MockAiTaskProcessor fallbackProcessor,
        ILogger<OllamaTaskProcessor> logger)
    {
        _httpClient = httpClient;
        _options = options.Value;
        _fallbackProcessor = fallbackProcessor;
        _logger = logger;
    }

    public async Task<AiProcessingResult> ProcessAsync(
        TaskType taskType,
        string? customTypeName,
        string inputData,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(inputData);

        if (taskType == TaskType.SpeechToText)
        {
            _logger.LogInformation("SpeechToText is using mock fallback because Ollama text models do not handle audio input directly.");
            return await _fallbackProcessor.ProcessAsync(taskType, customTypeName, inputData, cancellationToken);
        }

        var prompt = BuildPrompt(taskType, customTypeName, inputData.Trim());
        var requestBody = new OllamaGenerateRequest
        {
            Model = _options.Model,
            Prompt = prompt,
            Stream = false
        };

        using var response = await _httpClient.PostAsJsonAsync("api/generate", requestBody, cancellationToken);
        var payload = await response.Content.ReadFromJsonAsync<OllamaGenerateResponse>(cancellationToken: cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = payload?.Error
                ?? $"Ollama request failed with status code {(int)response.StatusCode}.";
            throw new InvalidOperationException(errorMessage);
        }

        if (string.IsNullOrWhiteSpace(payload?.Response))
        {
            throw new InvalidOperationException("Ollama returned an empty result.");
        }

        var tokensUsed = (payload?.PromptEvalCount ?? 0) + (payload?.EvalCount ?? 0);
        return new AiProcessingResult(
            payload.Response.Trim(),
            _options.Model,
            tokensUsed > 0 ? tokensUsed : null);
    }

    private static string BuildPrompt(TaskType taskType, string? customTypeName, string input)
    {
        return taskType switch
        {
            TaskType.TextSummarization =>
                $"""
                Ban la tro ly AI chuyen tom tat van ban.
                Hay tom tat noi dung sau bang tieng Viet, ngan gon, ro rang, giu lai y chinh va khong them thong tin khong co trong input.

                INPUT:
                {input}
                """,
            TaskType.Translation =>
                $"""
                Ban la tro ly AI chuyen dich.
                Hay dich noi dung sau sang tieng Viet tu nhien, giu dung y nghia, thuat ngu va van phong quan trong.

                INPUT:
                {input}
                """,
            TaskType.Custom =>
                $"""
                Ban la tro ly AI thuc hien mot tac vu tuy chinh.
                Loai task nguoi dung yeu cau: {customTypeName?.Trim() ?? "Custom task"}.
                Hay xu ly noi dung dau vao theo dung yeu cau cua loai task nay, tra ve ket qua ro rang, huu ich va khong bo sung thong tin khong can thiet.

                INPUT:
                {input}
                """,
            _ =>
                input
        };
    }

    private sealed class OllamaGenerateRequest
    {
        [JsonPropertyName("model")]
        public string Model { get; set; } = string.Empty;

        [JsonPropertyName("prompt")]
        public string Prompt { get; set; } = string.Empty;

        [JsonPropertyName("stream")]
        public bool Stream { get; set; }
    }

    private sealed class OllamaGenerateResponse
    {
        [JsonPropertyName("response")]
        public string? Response { get; set; }

        [JsonPropertyName("prompt_eval_count")]
        public int? PromptEvalCount { get; set; }

        [JsonPropertyName("eval_count")]
        public int? EvalCount { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }
}
