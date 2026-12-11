using System.Text;
using System.Text.Json;

namespace VoiceErp.Application.Routing;

/// <summary>
/// Builds the spoken answer straight from the tool result, no model involved.
/// Used on the fast path; returns null when the data shape is not one it knows.
/// </summary>
public static class TemplateComposer
{
    public static string? TryCompose(string toolResultJson)
    {
        try
        {
            using var doc = JsonDocument.Parse(toolResultJson);
            var root = doc.RootElement;
            var sb = new StringBuilder();

            if (root.TryGetProperty("total", out var total))
            {
                var name = root.GetProperty("branchName").GetString();
                var currency = root.GetProperty("currency").GetString();
                sb.Append($"مبيعات {name} النهاردة {total.GetDecimal():0} {currency}.");
                return sb.ToString();
            }

            if (root.TryGetProperty("items", out var items))
            {
                if (items.GetArrayLength() == 0) return "مفيش أصناف ناقصة في الفرع ده.";

                sb.Append("الأصناف الناقصة: ");
                var parts = new List<string>();
                foreach (var item in items.EnumerateArray())
                {
                    parts.Add($"{item.GetProperty("productName").GetString()} باقي منه {item.GetProperty("onHand").GetDecimal():0} {item.GetProperty("unit").GetString()}");
                }
                sb.Append(string.Join("، و", parts));
                sb.Append('.');
                return sb.ToString();
            }
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }

        return null;
    }
}
