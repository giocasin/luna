using Luna.ContentWriting.Core.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Accept both string ("BlogPost") and integer (1) for enums
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

// .NET 10 built-in OpenAPI (no Swashbuckle needed)
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((doc, _, _) =>
    {
        doc.Info.Title = "Content Writing Helper API";
        doc.Info.Version = "v1";
        doc.Info.Description = "AI-powered writing assistant using Claude. Generate, improve, translate, and remix blog posts, LinkedIn posts, technical docs, and emails.";
        return Task.CompletedTask;
    });
});

builder.Services.AddHttpClient<IClaudeService, ClaudeService>();
builder.Services.AddScoped<IContentWritingService, ContentWritingService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// OpenAPI JSON → /openapi/v1.json
app.MapOpenApi();

// Scalar UI → /scalar/v1  (sostituisce Swagger UI)
app.MapScalarApiReference();

app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Redirect root → Scalar UI so localhost:5000 doesn't 404
app.MapGet("/", () => Results.Redirect("/scalar/v1"));

app.Run();