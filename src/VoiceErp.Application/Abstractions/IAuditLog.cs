namespace VoiceErp.Application.Abstractions;

public interface IAuditLog
{
    Task WriteAsync(Guid tenantId, Guid? userId, string action, string detail, CancellationToken ct);
    Task<bool> VerifyChainAsync(Guid tenantId, CancellationToken ct);
}
