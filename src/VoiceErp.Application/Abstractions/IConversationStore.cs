using VoiceErp.Domain.Entities;

namespace VoiceErp.Application.Abstractions;

public interface IConversationStore
{
    Task<Conversation> CreateAsync(Guid userId, string locale, CancellationToken ct);
    Task<Conversation?> GetAsync(Guid conversationId, CancellationToken ct);
    Task AppendTurnAsync(Turn turn, CancellationToken ct);
}
