using System.Text.Json;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Infrastructure.Security;

/// <summary>Deny by default: tool permission first, then branch scope.</summary>
public sealed class PolicyGate : IPolicyGate
{
    public PolicyDecision Check(ITenantContext context, IAssistantTool tool, string argumentsJson)
    {
        if (!context.Permissions.Contains(tool.RequiredPermission))
            return new PolicyDecision(false, "AUTH_DENIED");

        var branch = ReadBranch(argumentsJson);
        if (string.IsNullOrWhiteSpace(branch))
            return new PolicyDecision(false, "TOOL_ARGS_INVALID");

        if (!context.CompanyWide && !context.Permissions.Contains($"branch:{branch.ToUpperInvariant()}"))
            return new PolicyDecision(false, "SCOPE_DENIED");

        return new PolicyDecision(true, null);
    }

    private static string? ReadBranch(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.TryGetProperty("branchId", out var b) ? b.GetString() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
