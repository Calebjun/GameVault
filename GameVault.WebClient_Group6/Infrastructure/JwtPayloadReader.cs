using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace GameVault.WebClient.Infrastructure;

/// <summary>
/// Reads the email and role claims out of a JWT for the status badge.
/// It doesn't verify the signature. The API does that on every request
/// so the client only needs the values for display.
/// </summary>
public static class JwtPayloadReader
{
    // The API might write short names ("role) or full ClaimTypes URIs
    // depending on which token handler it uses, so check both
    private static readonly string[] EmailKeys = { "Email", ClaimTypes.Email };
    private static readonly string[] RoleKeys = { "role", "roles", ClaimTypes.Role };

    /// <summary>Returns (email, role). Either value is null if missing or the token is malformed.</summary>
    public static (string? Email, string? Role) Read(string token)
    {
        try
        {
            var parts = token.Split('.');
            if (parts.Length < 2)
            {
                return (null, null);
            }

            var json = Encoding.UTF8.GetString(Base64UrlDecode(parts[1]));
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            return (FindString(root, EmailKeys), FindString(root, RoleKeys));
        }
        catch (Exception ex) when (ex is FormatException or JsonException or InvalidOperationException)
        {
            return (null, null);
        }
    }

    private static string? FindString(JsonElement root, String[] keys)
    {
        foreach (var key in keys)
        {
            if (!root.TryGetProperty(key, out var value))
            {
                continue;
            }
            if (value.ValueKind == JsonValueKind.String)
            {
                return value.GetString();
            }

            // A user with several roles gets a JSON array. Show the first one
            if (value.ValueKind == JsonValueKind.Array && value.GetArrayLength() > 0)
            {
                return value[0].GetString();
            }
        }

        return null;
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var s = input.Replace('-', '+').Replace('_', '/');
        switch (s.Length % 4)
        {
            case 2: s += "=="; break;
            case 3: s += "="; break;
        }

        return Convert.FromBase64String(s);
    }
}