using Luna.ContentWriting.Core.Models;
using Luna.ContentWriting.Core.Services;
using Microsoft.AspNetCore.Mvc;

namespace Luna.ContentWriting.Core.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ContentController : ControllerBase
{
    private readonly IContentWritingService _service;
    private readonly ILogger<ContentController> _logger;

    public ContentController(IContentWritingService service, ILogger<ContentController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Generate, improve, summarize, translate, or change the tone of content.
    /// </summary>
    [HttpPost("process")]
    [ProducesResponseType(typeof(ContentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContentResponse>> Process([FromBody] ContentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Input))
            return BadRequest("Input cannot be empty.");

        var result = await _service.ProcessAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Improve existing content with specific focus areas (e.g. clarity, seo, engagement).
    /// </summary>
    [HttpPost("improve")]
    [ProducesResponseType(typeof(ContentResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ContentResponse>> Improve([FromBody] ImproveRequest request)
    {
        _logger.LogInformation("Improve request received: {Request}", request);
        if (string.IsNullOrWhiteSpace(request.OriginalContent))
            return BadRequest("OriginalContent cannot be empty.");

        var result = await _service.ImproveAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Generate multiple variants of a post or article from a single topic.
    /// Useful for A/B testing or finding the best angle.
    /// </summary>
    [HttpPost("variants")]
    [ProducesResponseType(typeof(MultiVariantResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<MultiVariantResponse>> Variants([FromBody] MultiVariantRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Topic))
            return BadRequest("Topic cannot be empty.");

        if (request.Variants is < 1 or > 5)
            return BadRequest("Variants must be between 1 and 5.");

        var result = await _service.GenerateVariantsAsync(request);
        return Ok(result);
    }

    /// <summary>
    /// Health check endpoint.
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health() => Ok(new { status = "ok", timestamp = DateTime.UtcNow });
}
