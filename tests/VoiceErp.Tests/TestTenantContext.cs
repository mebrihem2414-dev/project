using VoiceErp.Application.Abstractions;

namespace VoiceErp.Tests;

public sealed class TestTenantContext : ITenantContext
{
    public Guid TenantId { get; init; } = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public Guid UserId { get; init; } = Guid.Parse("22222222-2222-2222-2222-222222222222");
    public IReadOnlySet<string> Permissions { get; init; } = new HashSet<string> { "sales.read", "stock.read", "branch:ARISH" };
    public IReadOnlySet<Guid> BranchScope { get; init; } = new HashSet<Guid>();
    public bool CompanyWide { get; init; }
    public string Locale { get; init; } = "ar-EG";
}
