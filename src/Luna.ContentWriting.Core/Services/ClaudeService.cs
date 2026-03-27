using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Luna.ContentWriting.Core.Services;

public record ClaudeMessage(
    [property: JsonPropertyName("role")] string Role,
    [property: JsonPropertyName("content")] string Content
);

public record ClaudeRequest(
    [property: JsonPropertyName("model")] string Model,
    [property: JsonPropertyName("max_tokens")] int MaxTokens,
    [property: JsonPropertyName("system")] string System,
    [property: JsonPropertyName("messages")] List<ClaudeMessage> Messages
);

public record ClaudeContentBlock(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("text")] string? Text
);

public record ClaudeUsage(
    [property: JsonPropertyName("input_tokens")] int InputTokens,
    [property: JsonPropertyName("output_tokens")] int OutputTokens
);

public record ClaudeResponse(
    [property: JsonPropertyName("content")] List<ClaudeContentBlock> Content,
    [property: JsonPropertyName("usage")] ClaudeUsage Usage
);

public interface IClaudeService
{
    Task<(string Text, int Tokens)> CompleteAsync(string systemPrompt, string userMessage, int maxTokens = 2000);
}

public class ClaudeService : IClaudeService
{
    private readonly HttpClient _http;
    private readonly ILogger<ClaudeService> _logger;
    private const string Model = "claude-opus-4-5-20251101";
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";

    public ClaudeService(HttpClient http, IConfiguration config, ILogger<ClaudeService> logger)
    {
        _http = http;
        _logger = logger;

        var apiKey = config["Anthropic:ApiKey"]
            ?? throw new InvalidOperationException("Anthropic:ApiKey not configured.");

        _http.DefaultRequestHeaders.Add("x-api-key", apiKey);
        _http.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
        _http.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<(string Text, int Tokens)> CompleteAsync(string systemPrompt, string userMessage, int maxTokens = 2000)
    {
        var request = new ClaudeRequest(
            Model: Model,
            MaxTokens: maxTokens,
            System: systemPrompt,
            Messages: [new ClaudeMessage("user", userMessage)]
        );

        var json = JsonSerializer.Serialize(request);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        _logger.LogInformation("Calling Claude API — action: {Length} chars input", userMessage.Length);

        var response = await _http.PostAsync(ApiUrl, content);

        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Anthropic API error {Status}: {Body}", (int)response.StatusCode, responseJson);
            throw new HttpRequestException(
                $"Anthropic API returned {(int)response.StatusCode}: {responseJson}",
                null,
                response.StatusCode
            );
        }
        var result = JsonSerializer.Deserialize<ClaudeResponse>(responseJson)
            ?? throw new InvalidOperationException("Failed to deserialize Claude response.");

        var text = result.Content.FirstOrDefault(c => c.Type == "text")?.Text ?? string.Empty;
        var tokens = result.Usage.InputTokens + result.Usage.OutputTokens;

        return (text, tokens);
    }
}