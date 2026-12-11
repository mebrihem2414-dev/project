namespace VoiceErp.Application.Erp;

/// <summary>Canonical ERP model. Every customer ERP gets a mapping adapter onto this.</summary>
public sealed record SalesSummary(
    string BranchId,
    string BranchName,
    DateOnly From,
    DateOnly To,
    decimal Total,
    int InvoiceCount,
    string Currency);

public sealed record LowStockItem(
    string ProductId,
    string ProductName,
    decimal OnHand,
    decimal ReorderLevel,
    string Unit);
