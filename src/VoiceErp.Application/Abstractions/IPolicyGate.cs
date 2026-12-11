namespace VoiceErp.Application.Abstractions;

public sealed record PolicyDecision(bool Allowed, string? ReasonCode);

public interface IPolicyGate
{
    /// <summary>RBAC plus branch scope plus tenant. Deny by default.</summary>
    PolicyDecision Check(ITenantContext context, IAssistantTool tool, string argumentsJson);
}
