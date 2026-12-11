using System.Text.Json;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Application.Routing;

/// <summary>
/// The hot path. Most real questions are one of a handful of shapes, and answering them with a
/// model costs seconds and can be wrong. This router resolves them deterministically in
/// microseconds and returns null when it is not sure, so the model only sees the long tail.
/// </summary>
public sealed class FastRouter
{
    private static readonly string[] SalesWords = ["مبيعات", "المبيعات", "بيع", "sales", "revenue", "ايراد", "إيراد"];
    private static readonly string[] StockWords = ["مخزون", "المخزون", "ناقص", "نواقص", "stock", "inventory"];

    public async Task<LlmResponse?> TryRouteAsync(
        string utterance, IBranchDirectory directory, CancellationToken ct)
    {
        var text = utterance.Trim();
        if (text.Length == 0) return null;

        var intent = SalesWords.Any(w => text.Contains(w, StringComparison.OrdinalIgnoreCase)) ? "get_branch_sales"
            : StockWords.Any(w => text.Contains(w, StringComparison.OrdinalIgnoreCase)) ? "get_low_stock"
            : null;

        if (intent is null) return null;

        var branches = await directory.ListAsync(ct);
        var matches = branches
            .Where(b => b.Aliases.Any(a => text.Contains(a, StringComparison.OrdinalIgnoreCase)))
            .ToList();

        if (matches.Count != 1) return null;

        var branchId = matches[0].ErpBranchId;
        var period = text.Contains("الشهر", StringComparison.Ordinal) || text.Contains("month", StringComparison.OrdinalIgnoreCase) ? "month"
            : text.Contains("الاسبوع", StringComparison.Ordinal) || text.Contains("الأسبوع", StringComparison.Ordinal) || text.Contains("week", StringComparison.OrdinalIgnoreCase) ? "week"
            : "today";

        var arguments = intent == "get_branch_sales"
            ? JsonSerializer.Serialize(new { branchId, period })
            : JsonSerializer.Serialize(new { branchId, threshold = 20 });

        return new LlmResponse(null, [new LlmToolCall(intent, arguments)]);
    }
}
