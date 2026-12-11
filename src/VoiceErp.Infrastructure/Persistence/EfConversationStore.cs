using Microsoft.EntityFrameworkCore;
using VoiceErp.Application.Abstractions;
using VoiceErp.Domain.Entities;

namespace VoiceErp.Infrastructure.Persistence;

public sealed class EfConversationStore(VoiceErpDbContext db, ITenantContext tenant) : IConversationStore
{
    public async Task<Conversation> CreateAsync(Guid userId, string locale, CancellationToken ct)
    {
        var conversation = new Conversation { TenantId = tenant.TenantId, UserId = userId, Locale = locale };
        db.Conversations.Add(conversation);
        await db.SaveChangesAsync(ct);
        return conversation;
    }

    public Task<Conversation?> GetAsync(Guid conversationId, CancellationToken ct) =>
        db.Conversations
            .Include(c => c.Turns)
            .FirstOrDefaultAsync(c => c.Id == conversationId && c.TenantId == tenant.TenantId, ct);

    public async Task AppendTurnAsync(Turn turn, CancellationToken ct)
    {
        db.Turns.Add(turn);
        await db.SaveChangesAsync(ct);
    }
}
