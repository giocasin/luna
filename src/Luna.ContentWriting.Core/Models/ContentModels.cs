using System.Text.Json.Serialization;

namespace Luna.ContentWriting.Core.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContentType
{
    BlogPost,       // 0
    LinkedInPost,   // 1
    TechnicalDoc,   // 2
    Email           // 3
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum ContentAction
{
    Generate,   // 0
    Improve,    // 1
    Summarize,  // 2
    Translate,  // 3
    ChangeTone  // 4
}

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum Tone
{
    Professional,   // 0
    Casual,         // 1
    Technical,      // 2
    Persuasive,     // 3
    Friendly        // 4
}

public record ContentRequest(
    ContentType ContentType,
    ContentAction Action,
    string Input,
    Tone Tone = Tone.Professional,
    string? TargetLanguage = null,
    string? AdditionalInstructions = null
);

public record ContentResponse(
    string Result,
    string? Suggestions,
    int TokensUsed,
    ContentType ContentType,
    ContentAction Action
);

public record ImproveRequest(
    string OriginalContent,
    ContentType ContentType,
    string[]? FocusAreas = null, // optional: e.g. ["clarity", "engagement", "seo"]
    Tone Tone = Tone.Professional
);

public record MultiVariantRequest(
    ContentType ContentType,
    string Topic,
    int Variants = 3,
    Tone Tone = Tone.Professional
);

public record MultiVariantResponse(
    List<string> Variants,
    string Topic,
    ContentType ContentType
);