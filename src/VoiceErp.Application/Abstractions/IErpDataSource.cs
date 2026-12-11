using VoiceErp.Application.Erp;

namespace VoiceErp.Application.Abstractions;

/// <summary>
/// The only way to reach customer ERP data. May be remote (Hybrid topology: on-prem Data Agent),
/// so every member is async and cancellation aware.
/// </summary>
public interface IErpDataSource
{
    Task<SalesSummary> GetSalesAsync(string erpBranchId, DateOnly from, DateOnly to, CancellationToken ct);
    Task<IReadOnlyList<LowStockItem>> GetLowStockAsync(string erpBranchId, decimal threshold, CancellationToken ct);
    Task<bool> BranchExistsAsync(string erpBranchId, CancellationToken ct);
}
