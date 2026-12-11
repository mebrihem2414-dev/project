namespace VoiceErp.Application.Abstractions;

public sealed record BranchAlias(string ErpBranchId, IReadOnlyList<string> Aliases);

/// <summary>Entity resolution: the Arabic and English names staff actually say, mapped to ERP ids.</summary>
public interface IBranchDirectory
{
    Task<IReadOnlyList<BranchAlias>> ListAsync(CancellationToken ct);
}
