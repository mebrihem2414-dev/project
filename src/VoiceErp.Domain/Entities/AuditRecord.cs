using VoiceErp.Domain.Common;

namespace VoiceErp.Domain.Entities;

/// <summary>Append only, hash chained: each record carries the hash of the one before it.</summary>
public class AuditRecord : Entity
{
    /// <summary>Monotonic per tenant. Ordering key for the hash chain.</summary>
    public long Sequence { get; set; }

    public Guid? UserId { get; set; }
    public required string Action { get; set; }
    public required string Detail { get; set; }
    public required string PreviousHash { get; set; }
    public required string Hash { get; set; }
}
