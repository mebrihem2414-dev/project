using VoiceErp.Application.Abstractions;

namespace VoiceErp.Application.Routing;

/// <summary>
/// Deterministic router first, model second. Known shapes are answered without touching the LLM;
/// anything else falls through to it. This is what makes the product fast without a bigger machine.
/// </summary>
public sealed class HybridLlmClient(
    FastRouter router,
    IBranchDirectory directory,
    ILlmClient fallback) : ILlmClient
{
    public async Task<LlmResponse> PlanAsync(string utterance, string toolSchemasJson, CancellationToken ct)
    {
        var routed = await router.TryRouteAsync(utterance, directory, ct);
        return routed ?? await fallback.PlanAsync(utterance, toolSchemasJson, ct);
    }

    public async IAsyncEnumerable<string> ComposeAsync(
        string utterance, string toolResultJson, string locale,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        var templated = TemplateComposer.TryCompose(toolResultJson);
        if (templated is not null)
        {
            yield return templated;
            yield break;
        }

        await foreach (var chunk in fallback.ComposeAsync(utterance, toolResultJson, locale, ct))
            yield return chunk;
    }
}
