using VoiceErp.Domain.Common;

namespace VoiceErp.Domain.Entities;

public class MemoryItem : Entity
{
    public Guid UserId { get; set; }
    public required string Content { get; set; }
    public string Kind { get; set; } = "preference";
    public bool Deleted { get; set; }
}
