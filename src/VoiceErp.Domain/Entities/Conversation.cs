using VoiceErp.Domain.Common;

namespace VoiceErp.Domain.Entities;

public class Conversation : Entity
{
    public Guid UserId { get; set; }
    public string Locale { get; set; } = "ar-EG";
    public List<Turn> Turns { get; set; } = [];
}

public class Turn : Entity
{
    public Guid ConversationId { get; set; }
    public int Sequence { get; set; }
    public required string Utterance { get; set; }
    public string? ToolName { get; set; }
    public string? ToolArgumentsJson { get; set; }
    public string? Answer { get; set; }
    public bool Verified { get; set; }
    public long LatencyMs { get; set; }
}
