using VoiceErp.Application.Abstractions;

namespace VoiceErp.Api.Hosting;

/// <summary>
/// Development only: the edge resolves identity from headers.
/// In production this comes from the OIDC token, see docs/04-SECURITY.md.
/// </summary>
public sealed class HeaderTenantContext(IHttpContextAccessor accessor) : ITenantContext
{
    private readonly IHeaderDictionary _headers = accessor.HttpContext?.Request.Headers ?? new HeaderDictionary();

    public Guid TenantId => Guid.TryParse(_headers["X-Tenant-Id"], out var id) ? id : Guid.Empty;
    public Guid UserId => Guid.TryParse(_headers["X-User-Id"], out var id) ? id : Guid.Empty;
    public string Locale => _headers["X-Locale"].FirstOrDefault() ?? "ar-EG";

    public IReadOnlySet<string> Permissions =>
        (_headers["X-Permissions"].FirstOrDefault() ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

    public IReadOnlySet<Guid> BranchScope =>
        (_headers["X-Branch-Scope"].FirstOrDefault() ?? string.Empty)
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => Guid.TryParse(x, out var g) ? g : Guid.Empty)
            .ToHashSet();

    public bool CompanyWide =>
        string.Equals(_headers["X-Company-Wide"].FirstOrDefault(), "true", StringComparison.OrdinalIgnoreCase);
}
