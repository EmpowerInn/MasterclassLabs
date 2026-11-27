using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };
var llm = new ChatModel(http, Setting("AI_URL"), Setting("AI_KEY"),
    Setting("AI_MODEL"));

var planner = new Agent("Planner", llm,
    "You are a software architect. Break the task into at most four " +
    "numbered implementation steps for a C# developer. Do not write code.");
var developer = new Agent("Developer", llm,
    "You are a senior C# developer. Write one complete, compilable C# " +
    "method that implements the task. Return only the code.");
var reviewer = new Agent("Reviewer", llm,
    "You are a strict code reviewer. If the code is correct, safe and " +
    "meets every requirement, reply with the single word APPROVED. " +
    "Otherwise list each problem as a short bullet point.");

const string Assignment =
    "Write a C# method decimal Quote(int nights, decimal rate) for a " +
    "hotel. Throw ArgumentOutOfRangeException when nights < 1 or " +
    "rate < 0. Apply a 10% discount for 7 or more nights and round " +
    "the result to 2 decimal places.";

string plan = await planner.RunAsync(Assignment);
Show(planner.Name, plan);

string code = await developer.RunAsync(
    $"Task:\n{Assignment}\n\nPlan:\n{plan}");

for (int round = 1; round <= 3; round++)
{
    string review = await reviewer.RunAsync(
        $"Task:\n{Assignment}\n\nCode:\n{code}");
    Show($"{reviewer.Name} (round {round})", review);
    bool approved = review.Trim()
        .StartsWith("APPROVED", StringComparison.OrdinalIgnoreCase);
    if (approved)
        break;

    code = await developer.RunAsync(
        $"Task:\n{Assignment}\n\nYour previous code:\n{code}\n\n" +
        $"Fix these review comments and return the complete " +
        $"method:\n{review}");
}

Show("Final code", code);
Console.Write("Human approval - accept this code? (y/n) ");
bool accepted = Console.ReadLine()?.Trim().ToLowerInvariant() == "y";
Console.WriteLine(accepted
    ? "Accepted: add the method to the project and run the unit tests."
    : "Rejected: refine the task or the agent instructions and try again.");
Console.WriteLine($"Total tokens used: {llm.TotalTokens}");

static string Setting(string name) =>
    Environment.GetEnvironmentVariable(name)
    ?? throw new InvalidOperationException($"Set the {name} variable.");

static void Show(string title, string text) =>
    Console.WriteLine(
        $"--- {title} ---{Environment.NewLine}{text}{Environment.NewLine}");

// One model endpoint shared by all agents; counts tokens for cost tracking.
sealed class ChatModel(HttpClient http, string url, string key, string model)
{
    public int TotalTokens { get; private set; }

    public async Task<string> CompleteAsync(string instructions, string input)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", key);
        request.Content = JsonContent.Create(new
        {
            model,
            messages = new[]
            {
                new { role = "system", content = instructions },
                new { role = "user", content = input }
            }
        });

        using HttpResponseMessage response = await http.SendAsync(request);
        string body = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"{(int)response.StatusCode}: {body}");

        JsonNode json = JsonNode.Parse(body)!;
        TotalTokens += json["usage"]?["total_tokens"]?.GetValue<int>() ?? 0;
        return json["choices"]![0]!["message"]!["content"]!
            .GetValue<string>();
    }
}

// An agent is a name plus instructions that specialize the shared model.
sealed class Agent(string name, ChatModel model, string instructions)
{
    public string Name => name;

    public Task<string> RunAsync(string input) =>
        model.CompleteAsync(instructions, input);
}
