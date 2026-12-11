using VoiceErp.Domain.Common;

namespace VoiceErp.Domain.Entities;

public class Branch : Entity
{
    public required string Name { get; set; }
    public required string ErpBranchId { get; set; }
    /// <summary>Arabic and English aliases used for entity resolution.</summary>
    public List<string> Aliases { get; set; } = [];
}
