using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Infrastructure.Ai;

/// <summary>
/// Talks to llama.cpp's llama-server (OpenAI compatible /v1/chat/completions).
/// Tuned for the ERP assistant: greedy decoding, a hard token cap, and a JSON-schema
/// constrained planner call so the model can only answer with a tool call or a short question.
/// </summary>
public sealed class LlamaServerClient(HttpClient http, LlamaOptions options) : ILlmClient
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<LlmResponse> PlanAsync(string utterance, string toolSchemasJson, CancellationToken ct)
    {
        var system = options.PlannerSystemPrompt.Replace("{TOOLS}", toolSchemasJson);

        var body = new
        {
            model = options.Model,
            temperature = 0.0,
            max_tokens = options.PlanMaxTokens,
            stream = false,
            response_format = new { type = "json_object" },
            messages = new object[]
            {
                new { role = "system", content = system },
                new { role = "user", content = utterance }
            }
        };

        using var response = await http.PostAsJsonAsync("/v1/chat/completions", body, Json, ct);
        response.EnsureSuccessStatusCode();

        var payload = await response.Content.ReadFromJsonAsync<ChatCompletion>(Json, ct);
        var content = payload?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;

        return ParsePlan(content);
    }

    public async IAsyncEnumerable<string> ComposeAsync(
        string utterance, string toolResultJson, string locale, [EnumeratorCancellation] CancellationToken ct)
    {
        var system = options.ComposerSystemPrompt.Replace("{LOCALE}", locale).Replace("{DATA}", toolResultJson);

        var body = new
        {
            model = options.Model,
            temperature = 0.2,
            max_tokens = options.ComposeMaxTokens,
            stream = true,
            messages = new object[]
            {
                new { role = "system", content = system },
                new { role = "user", content = utterance }
            }
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "/v1/chat/completions")
        {
            Content = JsonContent.Create(body, options: Json)
        };

        using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream, Encoding.UTF8);

        while (!reader.EndOfStream)
        {
            ct.ThrowIfCancellationRequested();
            var line = await reader.ReadLineAsync(ct);
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (!line.StartsWith("data: ", StringComparison.Ordinal)) continue;

            var data = line[6..];
            if (data == "[DONE]") yield break;

            string? delta = null;
            try
            {
                using var doc = JsonDocument.Parse(data);
                delta = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("delta")
                    .TryGetProperty("content", out var c) ? c.GetString() : null;
            }
            catch (Exception ex) when (ex is JsonException or KeyNotFoundException)
            {
                continue;
            }

            if (!string.IsNullOrEmpty(delta)) yield return delta;
        }
    }

    /// <summary>
    /// The planner contract: either {"tool":"name","arguments":{...}} or {"question":"..."}.
    /// Anything else becomes a clarifying question, never a guess.
    /// </summary>
    internal static LlmResponse ParsePlan(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return new LlmResponse(null, []);

        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            if (root.TryGetProperty("question", out var question))
                return new LlmResponse(question.GetString(), []);

            if (root.TryGetProperty("tool", out var tool))
            {
                var name = tool.GetString() ?? string.Empty;
                var args = root.TryGetProperty("arguments", out var a) ? a.GetRawText() : "{}";
                return new LlmResponse(null, [new LlmToolCall(name, args)]);
            }
        }
        catch (JsonException)
        {
            // fall through to a clarifying question
        }

        return new LlmResponse("مش فاهم الطلب. تحدد تقصد مبيعات ولا مخزون؟", []);
    }

    private sealed record ChatCompletion(
        [property: JsonPropertyName("choices")] List<Choice>? Choices);

    private sealed record Choice(
        [property: JsonPropertyName("message")] Message? Message);

    private sealed record Message(
        [property: JsonPropertyName("content")] string? Content);
}

public sealed class LlamaOptions
{
    public string BaseAddress { get; set; } = "http://localhost:8081";
    public string Model { get; set; } = "qwen2.5-1.5b-instruct-q4_k_m";
    public int PlanMaxTokens { get; set; } = 96;
    public int ComposeMaxTokens { get; set; } = 220;
    public int RequestTimeoutSeconds { get; set; } = 60;

    public string PlannerSystemPrompt { get; set; } = """
        You are the planner for a voice ERP assistant used by Egyptian retail companies.
        You never answer the question yourself and you never invent data.
        You either call exactly one tool, or ask one short clarifying question in Egyptian Arabic.

        Answer with JSON only, one of these two shapes:
        {"tool":"<tool name>","arguments":{...}}
        {"question":"<one short question in Egyptian Arabic>"}

        Rules:
        - Use a tool for every question about sales, stock, products, employees or branches.
        - If the branch is missing or ambiguous, ask which branch instead of calling a tool.
        - Never put a number in the question. Never guess a branch.

        Available tools:
        {TOOLS}
        """;

    public string ComposerSystemPrompt { get; set; } = """
        You answer the user in {LOCALE}, in one or two short spoken sentences.
        You may use ONLY the numbers in the data below. Never compute, round or invent a number.
        If the data does not contain the answer, say you could not find it.

        Data:
        {DATA}
        """;
}
