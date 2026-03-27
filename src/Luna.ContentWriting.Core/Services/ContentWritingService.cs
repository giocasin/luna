using Luna.ContentWriting.Core.Models;
using Microsoft.Extensions.Logging;

namespace Luna.ContentWriting.Core.Services;

public interface IContentWritingService
{
    Task<ContentResponse> ProcessAsync(ContentRequest request);
    Task<ContentResponse> ImproveAsync(ImproveRequest request);
    Task<MultiVariantResponse> GenerateVariantsAsync(MultiVariantRequest request);
}

public class ContentWritingService : IContentWritingService
{
    private readonly IClaudeService _claude;
    private readonly ILogger<ContentWritingService> _logger;

    public ContentWritingService(IClaudeService claude, ILogger<ContentWritingService> logger)
    {
        _claude = claude;
        _logger = logger;
    }

    public async Task<ContentResponse> ProcessAsync(ContentRequest request)
    {
        var systemPrompt = PromptBuilder.BuildSystemPrompt(request.ContentType, request.Action, request.Tone);
        var userMessage = PromptBuilder.BuildUserMessage(request);

        var (raw, tokens) = await _claude.CompleteAsync(systemPrompt, userMessage);

        var (result, suggestions) = SplitResultAndSuggestions(raw);

        _logger.LogInformation("Content processed — type: {Type}, action: {Action}, tokens: {Tokens}",
            request.ContentType, request.Action, tokens);

        return new ContentResponse(result, suggestions, tokens, request.ContentType, request.Action);
    }

    public async Task<ContentResponse> ImproveAsync(ImproveRequest request)
    {
        var systemPrompt = PromptBuilder.BuildSystemPrompt(request.ContentType, ContentAction.Improve, request.Tone);
        var userMessage = PromptBuilder.BuildImprovePrompt(request);

        var (raw, tokens) = await _claude.CompleteAsync(systemPrompt, userMessage, maxTokens: 3000);
        var (result, suggestions) = SplitResultAndSuggestions(raw);

        return new ContentResponse(result, suggestions, tokens, request.ContentType, ContentAction.Improve);
    }

    public async Task<MultiVariantResponse> GenerateVariantsAsync(MultiVariantRequest request)
    {
        var systemPrompt = PromptBuilder.BuildSystemPrompt(request.ContentType, ContentAction.Generate, request.Tone);
        var userMessage = PromptBuilder.BuildVariantsPrompt(request);

        var (raw, _) = await _claude.CompleteAsync(systemPrompt, userMessage, maxTokens: 4000);

        var variants = ParseVariants(raw, request.Variants);

        return new MultiVariantResponse(variants, request.Topic, request.ContentType);
    }

    private static (string Result, string? Suggestions) SplitResultAndSuggestions(string raw)
    {
        var separator = "---SUGGESTIONS---";
        var idx = raw.IndexOf(separator, StringComparison.OrdinalIgnoreCase);

        if (idx < 0) return (raw.Trim(), null);

        return (
            raw[..idx].Trim(),
            raw[(idx + separator.Length)..].Trim()
        );
    }

    private static List<string> ParseVariants(string raw, int expectedCount)
    {
        var variants = new List<string>();

        for (int i = 1; i <= expectedCount; i++)
        {
            var startMarker = $"VARIANT {i}:";
            var endMarker = i < expectedCount ? $"VARIANT {i + 1}:" : null;

            var start = raw.IndexOf(startMarker, StringComparison.OrdinalIgnoreCase);
            if (start < 0) continue;

            start += startMarker.Length;
            var end = endMarker != null
                ? raw.IndexOf(endMarker, start, StringComparison.OrdinalIgnoreCase)
                : raw.Length;

            if (end < 0) end = raw.Length;

            var variant = raw[start..end].Trim();
            if (!string.IsNullOrWhiteSpace(variant))
                variants.Add(variant);
        }

        // Fallback: return the whole text if parsing failed
        if (variants.Count == 0 && !string.IsNullOrWhiteSpace(raw))
            variants.Add(raw.Trim());

        return variants;
    }
}
