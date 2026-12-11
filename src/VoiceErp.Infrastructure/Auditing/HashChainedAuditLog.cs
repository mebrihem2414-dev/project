using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using VoiceErp.Application.Abstractions;
using VoiceErp.Domain.Entities;
using VoiceErp.Infrastructure.Persistence;

namespace VoiceErp.Infrastructure.Auditing;

/// <summary>Append only. Each record hashes the previous one, so a deletion or edit breaks the chain.</summary>
public sealed class HashChainedAuditLog(VoiceErpDbContext db) : IAuditLog
{
    public async Task WriteAsync(Guid tenantId, Guid? userId, string action, string detail, CancellationToken ct)
    {
        var last = await db.AuditRecords
            .Where(r => r.TenantId == tenantId)
            .OrderByDescending(r => r.Sequence)
            .FirstOrDefaultAsync(ct);

        var previous = last?.Hash ?? "GENESIS";

        var record = new AuditRecord
        {
            TenantId = tenantId,
            UserId = userId,
            Action = action,
            Detail = detail,
            Sequence = (last?.Sequence ?? 0) + 1,
            PreviousHash = previous,
            Hash = ComputeHash(previous, action, detail)
        };

        db.AuditRecords.Add(record);
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> VerifyChainAsync(Guid tenantId, CancellationToken ct)
    {
        var records = await db.AuditRecords
            .Where(r => r.TenantId == tenantId)
            .OrderBy(r => r.Sequence)
            .ToListAsync(ct);

        var previous = "GENESIS";
        foreach (var record in records)
        {
            if (record.PreviousHash != previous) return false;
            if (record.Hash != ComputeHash(previous, record.Action, record.Detail)) return false;
            previous = record.Hash;
        }
        return true;
    }

    private static string ComputeHash(string previous, string action, string detail) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes($"{previous}|{action}|{detail}"))).ToLowerInvariant();
}
