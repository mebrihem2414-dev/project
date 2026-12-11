using VoiceErp.Domain.Common;

namespace VoiceErp.Domain.Entities;

public class AppUser : Entity
{
    public required string DisplayName { get; set; }
    public required string ExternalId { get; set; }
    public List<Guid> RoleIds { get; set; } = [];
    /// <summary>Deny-by-default: a user sees only the branches listed here.</summary>
    public List<Guid> BranchScope { get; set; } = [];
    public bool CompanyWide { get; set; }
}
