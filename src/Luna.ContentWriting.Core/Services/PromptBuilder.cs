using Luna.ContentWriting.Core.Models;

namespace Luna.ContentWriting.Core.Services;

public static class PromptBuilder
{
    public static string BuildSystemPrompt(ContentType contentType, ContentAction action, Tone tone) =>
        $"""
        You are an expert content writer and editor specializing in {DescribeContentType(contentType)}.
        
        Your writing style is {DescribeTone(tone)}.
        
        {GetContentTypeGuidelines(contentType)}
        
        {GetActionGuidelines(action)}
        
        Always respond with the content directly, without preamble like "Here is..." or "Sure!".
        Format your response clearly. If you include suggestions or notes, separate them with:
        ---SUGGESTIONS---
        """;

    public static string BuildUserMessage(ContentRequest req) =>
        req.Action switch
        {
            ContentAction.Generate =>
                $"""
                Create a {DescribeContentType(req.ContentType)} about the following topic:
                
                {req.Input}
                
                {(req.AdditionalInstructions != null ? $"Additional instructions: {req.AdditionalInstructions}" : "")}
                """,

            ContentAction.Improve =>
                $"""
                Improve the following {DescribeContentType(req.ContentType)}.
                Make it more engaging, clear, and effective while keeping the original message.
                
                ORIGINAL CONTENT:
                {req.Input}
                
                {(req.AdditionalInstructions != null ? $"Focus on: {req.AdditionalInstructions}" : "")}
                """,

            ContentAction.Summarize =>
                $"""
                Summarize the following content into a concise {DescribeContentType(req.ContentType)}.
                Keep the key points and main message.
                
                CONTENT TO SUMMARIZE:
                {req.Input}
                """,

            ContentAction.Translate =>
                $"""
                Translate the following content to {req.TargetLanguage ?? "English"}.
                Adapt it naturally — don't translate literally, keep the tone and intent.
                
                ORIGINAL:
                {req.Input}
                """,

            ContentAction.ChangeTone =>
                $"""
                Rewrite the following content with a {DescribeTone(req.Tone)} tone.
                Keep the same information and structure, only change the tone and style.
                
                ORIGINAL:
                {req.Input}
                """,

            _ => req.Input
        };

    public static string BuildImprovePrompt(ImproveRequest req)
    {
        var focusText = req.FocusAreas.Length > 0
            ? $"Focus specifically on improving: {string.Join(", ", req.FocusAreas)}."
            : string.Empty;

        return $"""
            Analyze and improve the following {DescribeContentType(req.ContentType)}.
            {focusText}
            Tone should be {DescribeTone(req.Tone)}.
            
            After the improved version, provide a brief list of what you changed and why.
            Separate with ---SUGGESTIONS---
            
            ORIGINAL CONTENT:
            {req.OriginalContent}
            """;
    }

    public static string BuildVariantsPrompt(MultiVariantRequest req) =>
        $"""
        Generate {req.Variants} different variants of a {DescribeContentType(req.ContentType)} about:
        
        {req.Topic}
        
        Each variant should have a different angle, hook, or structure.
        Tone: {DescribeTone(req.Tone)}.
        
        Format your response as:
        VARIANT 1:
        [content]
        
        VARIANT 2:
        [content]
        
        (and so on)
        """;

    private static string DescribeContentType(ContentType t) => t switch
    {
        ContentType.BlogPost => "technical blog posts",
        ContentType.LinkedInPost => "LinkedIn professional posts",
        ContentType.TechnicalDoc => "technical documentation",
        ContentType.Email => "professional emails",
        _ => "content"
    };

    private static string DescribeTone(Tone t) => t switch
    {
        Tone.Professional => "professional and authoritative",
        Tone.Casual => "casual and conversational",
        Tone.Technical => "precise and technical",
        Tone.Persuasive => "persuasive and compelling",
        Tone.Friendly => "warm and friendly",
        _ => "professional"
    };

    private static string GetContentTypeGuidelines(ContentType t) => t switch
    {
        ContentType.BlogPost =>
            "Blog posts should have a compelling headline, clear structure with sections, practical examples, and a strong conclusion or call to action.",
        ContentType.LinkedInPost =>
            "LinkedIn posts should start with a strong hook (first line is critical), use short paragraphs, include relevant hashtags at the end, and encourage engagement.",
        ContentType.TechnicalDoc =>
            "Technical documentation should be clear, structured with headers, include code examples where relevant, and be easy to scan.",
        ContentType.Email =>
            "Emails should have a clear subject line suggestion, concise body, and a clear call to action or next step.",
        _ => string.Empty
    };

    private static string GetActionGuidelines(ContentAction a) => a switch
    {
        ContentAction.Generate => "Create original, engaging content that provides real value to the reader.",
        ContentAction.Improve => "Enhance clarity, engagement, and impact while preserving the author's voice.",
        ContentAction.Summarize => "Extract the essence — keep what matters, remove what doesn't.",
        ContentAction.Translate => "Localize naturally — a good translation reads as if written natively.",
        ContentAction.ChangeTone => "Rewrite with the new tone while keeping all factual content intact.",
        _ => string.Empty
    };
}
