using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using VoiceErp.Application.Abstractions;

namespace VoiceErp.Infrastructure.Verification;

/// <summary>
/// Numeric faithfulness check: every number spoken must exist in the tool result.
/// Deliberately conservative, a false alarm is cheaper than a confident wrong figure.
/// </summary>
public sealed partial class ResponseVerifier : IResponseVerifier
{
    [GeneratedRegex(@"\d[\d,\.]*")]
    private static partial Regex NumberPattern();

    public VerificationResult Verify(string answer, string toolResultJson)
    {
        var violations = new List<string>();
        var allowed = ExtractNumbers(toolResultJson);

        foreach (Match match in NumberPattern().Matches(answer))
        {
            var normalized = Normalize(match.Value);
            if (normalized.Length == 0) continue;
            if (!allowed.Contains(normalized)) violations.Add(match.Value);
        }

        return new VerificationResult(violations.Count == 0, violations);
    }

    private static HashSet<string> ExtractNumbers(string json)
    {
        var set = new HashSet<string>(StringComparer.Ordinal);
        void Walk(JsonElement element)
        {
            switch (element.ValueKind)
            {
                case JsonValueKind.Number:
                    set.Add(Normalize(element.GetRawText()));
                    break;
                case JsonValueKind.String:
                    foreach (Match m in NumberPattern().Matches(element.GetString() ?? string.Empty))
                        set.Add(Normalize(m.Value));
                    break;
                case JsonValueKind.Object:
                    foreach (var p in element.EnumerateObject()) Walk(p.Value);
                    break;
                case JsonValueKind.Array:
                    foreach (var item in element.EnumerateArray()) Walk(item);
                    break;
            }
        }
        using var doc = JsonDocument.Parse(json);
        Walk(doc.RootElement);
        return set;
    }

    private static string Normalize(string raw)
    {
        var cleaned = raw.Replace(",", string.Empty).Trim();
        return decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var value)
            ? value.ToString("0.###", CultureInfo.InvariantCulture)
            : string.Empty;
    }
}
