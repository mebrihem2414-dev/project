using VoiceErp.Domain.Common;

namespace VoiceErp.Domain.Entities;

public class Role : Entity
{
    public required string Name { get; set; }
    /// <summary>Permission keys, for example "sales.read", "stock.read", "audit.read".</summary>
    public List<string> Permissions { get; set; } = [];
}
