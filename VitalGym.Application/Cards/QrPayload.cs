using System.Text.Json;

namespace VitalGym.Application.Cards;

public static class QrPayload
{
    private const string TypeName = "VG-MEMBER";

    public static string Build(Guid memberId, string memberCode)
        => JsonSerializer.Serialize(new { t = TypeName, id = memberId, c = memberCode });

    public static bool TryParse(string? payload, out Guid memberId, out string memberCode)
    {
        memberId = Guid.Empty;
        memberCode = string.Empty;

        if (string.IsNullOrWhiteSpace(payload))
        {
            return false;
        }

        try
        {
            using var doc = JsonDocument.Parse(payload);
            var root = doc.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                return false;
            }

            if (!root.TryGetProperty("t", out var type) || type.GetString() != TypeName)
            {
                return false;
            }

            if (!root.TryGetProperty("id", out var idElement) || !Guid.TryParse(idElement.GetString(), out memberId))
            {
                return false;
            }

            if (!root.TryGetProperty("c", out var codeElement))
            {
                return false;
            }

            var code = codeElement.GetString();
            if (string.IsNullOrWhiteSpace(code))
            {
                return false;
            }

            memberCode = code;
            return true;
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            return false;
        }
    }
}