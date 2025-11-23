using System.Text.Json;
using AiRssFeedSummarize;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<OpenRouterConfig>(builder.Configuration.GetSection("OpenRouter"));

builder.Services.AddSingleton<AiService>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapPost("/summarize", async (string rssUrl, AiService aiService) =>
{
    var result = await aiService.Summarize(rssUrl);
    return Results.Ok(result);
});

app.Run();

public record Message(
    string role,
    string content 
);

public record Choice(
    int index,
    string finish_reason,
    Message message
);

public record Usage(
    int prompt_tokens,
    int completion_tokens,
    int total_tokens
);

public record OpenRouterResponse
{
    public required string id { get; init; }
    public required string model { get; init; }
    public required long created { get; init; }
    public required IReadOnlyList<Choice> choices { get; init; } 
    public required Usage usage { get; init; }
}

public record NewsSummary(string title, string link, string summary);
