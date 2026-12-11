namespace VoiceErp.Application.Abstractions;

/// <summary>Immutable per request. Set at the edge, never mutated downstream.</summary>
public interface ITenantContext
{
    Guid TenantId { get; }
    Guid UserId { get; }
    IReadOnlySet<string> Permissions { get; }
    IReadOnlySet<Guid> BranchScope { get; }
    bool CompanyWide { get; }
    string Locale { get; }
}
