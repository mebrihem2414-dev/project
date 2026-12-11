using System.Text;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Tools.Catalog;

/// <summary>The semantic layer: only tools the caller may use are ever shown to the model.</summary>
public sealed class ToolCatalog(IEnumerable<IAssistantTool> tools) : IToolCatalog
{
    private readonly Dictionary<string, IAssistantTool> _tools =
        tools.ToDictionary(t => t.Name, StringComparer.OrdinalIgnoreCase);

    public string SchemaForUser(IReadOnlySet<string> permissions)
    {
        var sb = new StringBuilder();
        sb.Append('[');
        var first = true;
        foreach (var tool in _tools.Values.Where(t => permissions.Contains(t.RequiredPermission)))
        {
            if (!first) sb.Append(',');
            first = false;
            sb.Append($$"""{"name":"{{tool.Name}}","description":"{{tool.Description}}","parameters":{{tool.ArgumentsSchemaJson}}}""");
        }
        sb.Append(']');
        return sb.ToString();
    }

    public IAssistantTool? Resolve(string name) => _tools.GetValueOrDefault(name);
}
