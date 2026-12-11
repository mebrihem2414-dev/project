namespace VoiceErp.Application.Abstractions;

public sealed record LlmToolCall(string Name, string ArgumentsJson);

public sealed record LlmResponse(string? Text, IReadOnlyList<LlmToolCall> ToolCalls);

public interface ILlmClient
{
    /// <summary>
    /// Grammar constrained planning call: the model may only answer with a tool call
    /// from <paramref name="toolSchemas"/> or plain text (a clarifying question).
    /// </summary>
    Task<LlmResponse> PlanAsync(string utterance, string toolSchemasJson, CancellationToken ct);

    /// <summary>Composes the answer from tool results only. Streams sentence by sentence.</summary>
    IAsyncEnumerable<string> ComposeAsync(string utterance, string toolResultJson, string locale, CancellationToken ct);
}
