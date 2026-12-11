using System.Text.Json;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Tools.Tools;

public sealed class LowStockTool(IErpDataSource erp) : IAssistantTool
{
    public string Name => "get_low_stock";
    public string Description => "Products at or below their reorder level in one branch.";
    public string RequiredPermission => "stock.read";
    public string ArgumentsSchemaJson => """
    {"type":"object","properties":{"branchId":{"type":"string"},"threshold":{"type":"number"}},"required":["branchId"],"additionalProperties":false}
    """;

    public async Task<ToolOutcome> ExecuteAsync(ToolInvocation invocation, CancellationToken ct)
    {
        using var args = JsonDocument.Parse(invocation.ArgumentsJson);
        var branchId = args.RootElement.GetProperty("branchId").GetString()!;
        var threshold = args.RootElement.TryGetProperty("threshold", out var t) ? t.GetDecimal() : 20m;

        if (!await erp.BranchExistsAsync(branchId, ct))
            return new ToolOutcome(false, "{}", "unknown branch", "AMBIGUOUS_ENTITY");

        var items = await erp.GetLowStockAsync(branchId, threshold, ct);
        var json = JsonSerializer.Serialize(new { branchId, threshold, items }, JsonSerializerOptions.Web);
        return new ToolOutcome(true, json, $"{items.Count} items below reorder level");
    }
}
