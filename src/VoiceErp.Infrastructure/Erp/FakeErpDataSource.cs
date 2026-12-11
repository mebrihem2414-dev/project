using VoiceErp.Application.Abstractions;
using VoiceErp.Application.Erp;

namespace VoiceErp.Infrastructure.Erp;

/// <summary>
/// Seeded, deterministic stand-in for a customer ERP. Shipped until the real ERP schema arrives
/// (see docs/13-OPEN-QUESTIONS.md). Numbers are stable so tests and evals can assert on them.
/// </summary>
public sealed class FakeErpDataSource : IErpDataSource
{
    private static readonly string[] Branches = ["ARISH", "CAIRO", "ALEX"];

    public Task<bool> BranchExistsAsync(string erpBranchId, CancellationToken ct) =>
        Task.FromResult(Branches.Contains(erpBranchId, StringComparer.OrdinalIgnoreCase));

    public Task<SalesSummary> GetSalesAsync(string erpBranchId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        var days = Math.Max(1, to.DayNumber - from.DayNumber + 1);
        var seed = erpBranchId.ToUpperInvariant() switch
        {
            "ARISH" => 18450m,
            "CAIRO" => 42100m,
            "ALEX" => 27300m,
            _ => 0m
        };
        var name = erpBranchId.ToUpperInvariant() switch
        {
            "ARISH" => "فرع العريش",
            "CAIRO" => "فرع القاهرة",
            "ALEX" => "فرع الإسكندرية",
            _ => erpBranchId
        };
        return Task.FromResult(new SalesSummary(erpBranchId.ToUpperInvariant(), name, from, to, seed * days, days * 7, "EGP"));
    }

    public Task<IReadOnlyList<LowStockItem>> GetLowStockAsync(string erpBranchId, decimal threshold, CancellationToken ct)
    {
        IReadOnlyList<LowStockItem> items = erpBranchId.ToUpperInvariant() switch
        {
            "ARISH" => [new("P-1042", "زيت عافية 1 لتر", 6, 24, "كرتونة"), new("P-2210", "سكر ناعم 1 كجم", 11, 30, "كرتونة")],
            "CAIRO" => [new("P-3301", "شاي العروسة 250 جم", 9, 20, "كرتونة")],
            _ => []
        };
        return Task.FromResult(items);
    }
}
