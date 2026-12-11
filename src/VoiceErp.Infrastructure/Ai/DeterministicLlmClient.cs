using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Infrastructure.Ai;

/// <summary>
/// Offline planner used for tests, evals and the no-GPU demo path.
/// It is intentionally dumb: keyword intent to a single tool call, then a template answer
/// built only from the tool result. The real planner is LlamaServerClient (OpenAI compatible).
/// </summary>
public sealed class DeterministicLlmClient : ILlmClient
{
    private static readonly string[] SalesWords = ["مبيعات", "بيع", "sales", "revenue", "كاش", "ايراد"];
    private static readonly string[] StockWords = ["مخزون", "ناقص", "stock", "inventory", "نواقص"];
    private static readonly string[] BranchWords = ["العريش", "arish", "القاهرة", "cairo", "الاسكندرية", "alex"];

    public Task<LlmResponse> PlanAsync(string utterance, string toolSchemasJson, CancellationToken ct)
    {
        var text = utterance.ToLowerInvariant();
        var branch = ResolveBranch(text);

        if (branch is null)
            return Task.FromResult(new LlmResponse("عن أي فرع؟ العريش ولا القاهرة ولا الإسكندرية؟", []));

        if (SalesWords.Any(text.Contains))
        {
            var args = JsonSerializer.Serialize(new { branchId = branch, period = "today" });
            return Task.FromResult(new LlmResponse(null, [new LlmToolCall("get_branch_sales", args)]));
        }

        if (StockWords.Any(text.Contains))
        {
            var args = JsonSerializer.Serialize(new { branchId = branch, threshold = 20 });
            return Task.FromResult(new LlmResponse(null, [new LlmToolCall("get_low_stock", args)]));
        }

        return Task.FromResult(new LlmResponse("مش فاهم الطلب. تحب تسأل عن مبيعات فرع ولا مخزون؟", []));
    }

    public async IAsyncEnumerable<string> ComposeAsync(
        string utterance, string toolResultJson, string locale, [EnumeratorCancellation] CancellationToken ct)
    {
        using var doc = JsonDocument.Parse(toolResultJson);
        var root = doc.RootElement;
        var sb = new StringBuilder();

        if (root.TryGetProperty("total", out var total))
        {
            var name = root.GetProperty("branchName").GetString();
            var currency = root.GetProperty("currency").GetString();
            sb.Append($"مبيعات {name} النهاردة {total.GetDecimal():0} {currency}.");
        }
        else if (root.TryGetProperty("items", out var items))
        {
            if (items.GetArrayLength() == 0)
            {
                sb.Append("مفيش أصناف ناقصة في الفرع ده.");
            }
            else
            {
                sb.Append("الأصناف الناقصة: ");
                var parts = new List<string>();
                foreach (var item in items.EnumerateArray())
                {
                    parts.Add($"{item.GetProperty("productName").GetString()} باقي منه {item.GetProperty("onHand").GetDecimal():0} {item.GetProperty("unit").GetString()}");
                }
                sb.Append(string.Join("، و", parts));
                sb.Append('.');
            }
        }

        yield return sb.ToString();
        await Task.CompletedTask;
    }

    private static string? ResolveBranch(string text)
    {
        if (text.Contains("العريش") || text.Contains("arish")) return "ARISH";
        if (text.Contains("القاهرة") || text.Contains("cairo")) return "CAIRO";
        if (text.Contains("الاسكندرية") || text.Contains("alex")) return "ALEX";
        return null;
    }
}
