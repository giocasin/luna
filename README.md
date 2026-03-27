# ✍️ Luna

An AI-powered content writing assistant built with **ASP.NET Core** and the **Anthropic Claude API**.

Generate, improve, summarize, translate, and A/B-test content for blog posts, LinkedIn posts, technical documentation, and emails — all via a clean REST API.

> Built as a portfolio project to explore LLM integration patterns with C#/.NET.

---

## Features

| Action | Description |
|---|---|
| **Generate** | Create content from a topic or brief |
| **Improve** | Enhance existing content with targeted feedback |
| **Summarize** | Condense long content into the key points |
| **Translate** | Localize content naturally (not literally) |
| **Change Tone** | Rewrite from professional → casual, technical, persuasive, etc. |
| **Multi-Variant** | Generate 2-5 variants of the same post for A/B testing |

**Content types supported:** Blog Post · LinkedIn Post · Technical Documentation · Email

---

## Tech Stack

- **ASP.NET Core 10** — REST API
- **Anthropic Claude API** (`claude-opus-4-5`) — LLM backbone
- **Swagger / OpenAPI** — Interactive API docs at `/`
- **HttpClient** — Direct API integration (no SDK dependency)

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- An [Anthropic API key](https://console.anthropic.com/)

### Run locally

```bash
# Clone
git clone https://github.com/giocasin/luna
cd luna

# Set your API key (recommended: use .NET user secrets)
cd src/Luna.ContentWriting.Core
dotnet user-secrets init
dotnet user-secrets set "Anthropic:ApiKey" "sk-ant-..."

# Run
dotnet run

# Open Swagger UI
open http://localhost:5000
```

Alternatively, set the key in `appsettings.Development.json` (never commit this file — it's in `.gitignore`).

---

## API Endpoints

### `POST /api/content/process`

All-in-one endpoint for generate, improve, summarize, translate, change tone.

```json
{
  "contentType": "LinkedInPost",
  "action": "Generate",
  "tone": "Professional",
  "input": "I just transitioned from backend developer to AI Engineer. Here's what I learned in 90 days.",
  "additionalInstructions": "Include a hook, 3 key lessons, and a question to drive comments"
}
```

**Response:**
```json
{
  "result": "90 days ago, I had zero hands-on AI experience...",
  "suggestions": "Consider adding specific metrics or tools used to increase credibility.",
  "tokensUsed": 412,
  "contentType": "LinkedInPost",
  "action": "Generate"
}
```

---

### `POST /api/content/improve`

Deep improvement with specific focus areas.

```json
{
  "originalContent": "I wrote a blog post about microservices...",
  "contentType": "BlogPost",
  "focusAreas": ["clarity", "engagement", "seo"],
  "tone": "Technical"
}
```

---

### `POST /api/content/variants`

Generate multiple variants of the same post (great for testing different angles).

```json
{
  "contentType": "LinkedInPost",
  "topic": "Why every senior developer should learn about LLMs in 2026",
  "variants": 3,
  "tone": "Professional"
}
```

---

## Content Types & Tones

**ContentType:** `BlogPost` · `LinkedInPost` · `TechnicalDoc` · `Email`

**Action:** `Generate` · `Improve` · `Summarize` · `Translate` · `ChangeTone`

**Tone:** `Professional` · `Casual` · `Technical` · `Persuasive` · `Friendly`

---

## Project Structure

```
src/
  ContentWritingHelper/
    Controllers/       # REST endpoints
    Models/            # Request & response records
    Services/
      ClaudeService.cs       # HTTP client for Anthropic API
      PromptBuilder.cs       # Prompt templates per content type/action
      ContentWritingService.cs  # Orchestration logic
```

The interesting piece is `PromptBuilder.cs` — it builds optimized system prompts based on content type, action, and tone. This is where the "AI engineering" lives.

---

## What I Learned Building This

- How to structure system prompts for reliable, consistent output
- Parsing and splitting LLM responses (result vs suggestions)
- Clean service architecture for LLM-powered APIs in .NET
- How `HttpClient` + `IHttpClientFactory` works well for API integrations

---

## Roadmap

- [ ] Streaming responses (Server-Sent Events)
- [ ] Conversation history / multi-turn editing
- [ ] SEO keyword injection for blog posts
- [ ] Minimal frontend (React or Blazor)
- [ ] Docker support

---

## License

MIT — use it, fork it, improve it.
