using System.Text.Json;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Tools.Tools;

public sealed class BranchSalesTool(IErpDataSource erp, TimeProvider clock) : IAssistantTool
{
    public string Name => "get_branch_sales";
    public string Description => "Total sales for one branch over a period (today, week, month).";
    public string RequiredPermission => "sales.read";
    public string ArgumentsSchemaJson => """
    {"type":"object","properties":{"branchId":{"type":"string"},"period":{"type":"string","enum":["today","week","month"]}},"required":["branchId"],"additionalProperties":false}
    """;

    public async Task<ToolOutcome> ExecuteAsync(ToolInvocation invocation, CancellationToken ct)
    {
        using var args = JsonDocument.Parse(invocation.ArgumentsJson);
        var branchId = args.RootElement.GetProperty("branchId").GetString()!;
        var period = args.RootElement.TryGetProperty("period", out var p) ? p.GetString() : "today";

        var today = DateOnly.FromDateTime(clock.GetLocalNow().DateTime);
        var from = period switch
        {
            "week" => today.AddDays(-6),
            "month" => new DateOnly(today.Year, today.Month, 1),
            _ => today
        };

        if (!await erp.BranchExistsAsync(branchId, ct))
            return new ToolOutcome(false, "{}", "unknown branch", "AMBIGUOUS_ENTITY");

        var summary = await erp.GetSalesAsync(branchId, from, today, ct);
        var json = JsonSerializer.Serialize(summary, JsonSerializerOptions.Web);
        return new ToolOutcome(true, json, $"{summary.BranchName} {from:yyyy-MM-dd}..{today:yyyy-MM-dd}");
    }
}
