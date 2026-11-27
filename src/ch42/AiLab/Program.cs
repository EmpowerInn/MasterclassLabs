using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

const string Instructions =
    "You are a senior C# reviewer. Answer in at most three sentences.";
const string Question =
    "Why should hotel prices use decimal instead of double in C#?";

string provider = (args.Length > 0 ? args[0] : "claude").ToLowerInvariant();
using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(90) };

string answer = provider switch
{
    "claude" => await AskClaudeAsync(http),
    "chatgpt" => await AskChatCompletionsAsync(http,
        "https://api.openai.com/v1/chat/completions",
        "OPENAI_API_KEY", Setting("OPENAI_MODEL", "chat-latest")),
    "deepseek" => await AskChatCompletionsAsync(http,
        "https://api.deepseek.com/chat/completions",
        "DEEPSEEK_API_KEY", Setting("DEEPSEEK_MODEL", "deepseek-flash")),
    "perplexity" => await AskChatCompletionsAsync(http,
        "https://api.perplexity.ai/chat/completions",
        "PERPLEXITY_API_KEY", Setting("PERPLEXITY_MODEL", "sonar")),
    _ => throw new ArgumentException(
        "Use claude, chatgpt, deepseek or perplexity.")
};
Console.WriteLine($"[{provider}] {answer}");

static string Setting(string name, string? fallback = null) =>
    Environment.GetEnvironmentVariable(name) ?? fallback
    ?? throw new InvalidOperationException(
        $"Set the {name} environment variable.");

static async Task<JsonNode> SendAsync(
    HttpClient http, HttpRequestMessage request)
{
    using HttpResponseMessage response = await http.SendAsync(request);
    string body = await response.Content.ReadAsStringAsync();
    if (!response.IsSuccessStatusCode)
        throw new HttpRequestException($"{(int)response.StatusCode}: {body}");
    return JsonNode.Parse(body)!;
}

// Anthropic Messages API
static async Task<string> AskClaudeAsync(HttpClient http)
{
    using var request = new HttpRequestMessage(HttpMethod.Post,
        "https://api.anthropic.com/v1/messages");
    request.Headers.Add("x-api-key", Setting("ANTHROPIC_API_KEY"));
    request.Headers.Add("anthropic-version", "2023-06-01");
    request.Content = JsonContent.Create(new
    {
        model = Setting("ANTHROPIC_MODEL", "claude-sonnet-5-5"),
        max_tokens = 400,
        system = Instructions,
        messages = new[] { new { role = "user", content = Question } }
    });
    JsonNode json = await SendAsync(http, request);
    return json["content"]![0]!["text"]!.GetValue<string>();
}

// OpenAI Chat Completions format (used by OpenAI, DeepSeek and Perplexity)
static async Task<string> AskChatCompletionsAsync(
    HttpClient http, string url, string keyVariable, string model)
{
    using var request = new HttpRequestMessage(HttpMethod.Post, url);
    request.Headers.Authorization =
        new AuthenticationHeaderValue("Bearer", Setting(keyVariable));
    request.Content = JsonContent.Create(new
    {
        model,
        messages = new[]
        {
            new { role = "system", content = Instructions },
            new { role = "user", content = Question }
        }
    });
    JsonNode json = await SendAsync(http, request);
    string text =
        json["choices"]![0]!["message"]!["content"]!.GetValue<string>();

    // Perplexity also returns the URLs of the sources it used.
    if (json["citations"] is JsonArray sources && sources.Count > 0)
        text += Environment.NewLine + "Sources: " +
                string.Join(", ", sources.Select(s => s?.ToString()));
    return text;
}
