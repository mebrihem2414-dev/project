namespace VoiceErp.Application.Abstractions;

public sealed record ToolInvocation(string Name, string ArgumentsJson);

public sealed record ToolOutcome(bool Success, string DataJson, string Provenance, string? ErrorCode = null);

public interface IAssistantTool
{
    string Name { get; }
    string Description { get; }
    /// <summary>JSON schema for the arguments, handed to the model.</summary>
    string ArgumentsSchemaJson { get; }
    /// <summary>Permission required before the tool runs. Deny by default.</summary>
    string RequiredPermission { get; }
    Task<ToolOutcome> ExecuteAsync(ToolInvocation invocation, CancellationToken ct);
}

public interface IToolCatalog
{
    /// <summary>Only the tools this user is allowed to call, as JSON schema text for the planner.</summary>
    string SchemaForUser(IReadOnlySet<string> permissions);
    IAssistantTool? Resolve(string name);
}
