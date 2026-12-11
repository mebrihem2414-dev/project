using System.Diagnostics;
using System.Text.Json;
using System.Runtime.CompilerServices;
using VoiceErp.Application.Abstractions;
using VoiceErp.Application.Models;
using VoiceErp.Domain.Entities;

namespace VoiceErp.Application.Orchestration;

/// <summary>
/// The text half of the voice pipeline: plan, gate, execute, verify, compose.
/// Audio is a transport concern layered on top of these same events.
/// </summary>
public sealed class ConversationOrchestrator(
    ITenantContext tenant,
    ILlmClient llm,
    IToolCatalog catalog,
    IPolicyGate policy,
    IResponseVerifier verifier,
    IConversationStore store,
    IAuditLog audit,
    IErpDataSource erp)
{
    public async IAsyncEnumerable<AssistantEvent> HandleTextAsync(
        Guid conversationId,
        string utterance,
        [EnumeratorCancellation] CancellationToken ct)
    {
        var started = Stopwatch.GetTimestamp();
        var turn = new Turn
        {
            TenantId = tenant.TenantId,
            ConversationId = conversationId,
            Utterance = utterance
        };

        var conversation = await store.GetAsync(conversationId, ct);
        if (conversation is null)
        {
            yield return new ErrorEvent("CONVERSATION_NOT_FOUND", "Unknown conversation.");
            yield break;
        }

        turn.Sequence = conversation.Turns.Count + 1;
        yield return new TranscriptFinal(utterance);

        var plan = await llm.PlanAsync(utterance, catalog.SchemaForUser(tenant.Permissions), ct);

        if (plan.ToolCalls.Count == 0)
        {
            var question = string.IsNullOrWhiteSpace(plan.Text)
                ? "مش فاهم الطلب. تحب تسأل عن مبيعات فرع ولا مخزون؟"
                : plan.Text;
            turn.Answer = question;
            turn.Verified = true;
            turn.LatencyMs = (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            await store.AppendTurnAsync(turn, ct);
            yield return new ClarifyingQuestion(question);
            yield break;
        }

        var call = plan.ToolCalls[0];
        var tool = catalog.Resolve(call.Name);
        if (tool is null)
        {
            yield return new ErrorEvent("TOOL_NOT_FOUND", $"Unknown tool {call.Name}.");
            yield break;
        }

        // The model is untrusted: a branch id it invented must never reach the ERP.
        var branchId = TryReadBranch(call.ArgumentsJson);
        if (branchId is not null && !await erp.BranchExistsAsync(branchId, ct))
        {
            turn.Answer = "عن أي فرع؟ العريش ولا القاهرة ولا الإسكندرية؟";
            turn.Verified = true;
            turn.LatencyMs = (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            await store.AppendTurnAsync(turn, ct);
            yield return new ClarifyingQuestion(turn.Answer);
            yield break;
        }

        turn.ToolName = tool.Name;
        turn.ToolArgumentsJson = call.ArgumentsJson;
        yield return new ToolStarted(tool.Name);

        var decision = policy.Check(tenant, tool, call.ArgumentsJson);
        if (!decision.Allowed)
        {
            await audit.WriteAsync(tenant.TenantId, tenant.UserId, "tool.denied",
                $"{tool.Name} {decision.ReasonCode} {call.ArgumentsJson}", ct);
            turn.Answer = null;
            turn.LatencyMs = (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
            await store.AppendTurnAsync(turn, ct);
            yield return new ErrorEvent("SCOPE_DENIED", "الطلب ده بره صلاحياتك.");
            yield break;
        }

        ToolOutcome? outcome = null;
        var failed = false;
        try
        {
            outcome = await tool.ExecuteAsync(new ToolInvocation(tool.Name, call.ArgumentsJson), ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            failed = true;
        }

        if (failed || outcome is null)
        {
            yield return new ErrorEvent("ERP_UNAVAILABLE", "قاعدة البيانات مش متاحة دلوقتي.");
            yield break;
        }

        if (!outcome.Success)
        {
            yield return new ErrorEvent(outcome.ErrorCode ?? "TOOL_FAILED", outcome.Provenance);
            yield break;
        }

        yield return new ToolFinished(tool.Name, outcome.Provenance);

        var composed = new System.Text.StringBuilder();
        await foreach (var chunk in llm.ComposeAsync(utterance, outcome.DataJson, tenant.Locale, ct))
        {
            composed.Append(chunk);
            yield return new TextDelta(chunk);
        }

        var answer = composed.ToString();
        var check = verifier.Verify(answer, outcome.DataJson);

        turn.Answer = answer;
        turn.Verified = check.Ok;
        turn.LatencyMs = (long)Stopwatch.GetElapsedTime(started).TotalMilliseconds;
        await store.AppendTurnAsync(turn, ct);

        await audit.WriteAsync(tenant.TenantId, tenant.UserId, "tool.executed",
            $"{tool.Name} verified={check.Ok} violations={check.Violations.Count}", ct);

        if (!check.Ok)
        {
            // Never speak an unverified number: hand back the source figure instead.
            yield return new ErrorEvent("VERIFY_FAILED", "مش متأكد من الرقم ده، هقولك الرقم من المصدر.");
        }

        yield return new AnswerCompleted(turn.Id, check.Ok, outcome.Provenance);
    }

    private static string? TryReadBranch(string argumentsJson)
    {
        try
        {
            using var doc = JsonDocument.Parse(argumentsJson);
            return doc.RootElement.TryGetProperty("branchId", out var b) ? b.GetString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    public static string Serialize(object value) => JsonSerializer.Serialize(value);
}
