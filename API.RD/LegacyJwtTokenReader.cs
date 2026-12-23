using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;

namespace API;

internal static class LegacyJwtTokenReader
{
    public static SecurityToken ReadToken(string token, TokenValidationParameters _)
    {
        var tokenParts = token.Split('.');
        if (tokenParts.Length != 3)
        {
            throw new SecurityTokenMalformedException("JWT không đúng định dạng JWS compact.");
        }

        var headerBytes = Base64UrlEncoder.DecodeBytes(tokenParts[0]);
        var payloadBytes = Base64UrlEncoder.DecodeBytes(tokenParts[1]);

        using var headerDocument = JsonDocument.Parse(headerBytes);
        using var payloadDocument = JsonDocument.Parse(payloadBytes);

        var headerElement = headerDocument.RootElement;
        var payloadElement = payloadDocument.RootElement;
        if (headerElement.ValueKind != JsonValueKind.Object || payloadElement.ValueKind != JsonValueKind.Object)
        {
            throw new SecurityTokenMalformedException("JWT header hoặc payload không phải JSON object.");
        }

        var hasLegacyIssuedAt = payloadElement.TryGetProperty("iat", out var issuedAtElement)
            && issuedAtElement.ValueKind == JsonValueKind.String;

        var header = new JwtHeader();
        foreach (var property in headerElement.EnumerateObject())
        {
            header[property.Name] = ConvertJsonValue(property.Value);
        }

        var payload = new JwtPayload();
        foreach (var property in payloadElement.EnumerateObject())
        {
            if (property.Name == "iat" && hasLegacyIssuedAt)
            {
                continue;
            }

            payload[property.Name] = ConvertJsonValue(property.Value);
        }

        // Giữ nguyên các đoạn JWT gốc để thư viện vẫn xác thực chữ ký trên đúng dữ liệu đã ký.
        return new JwtSecurityToken(header, payload, tokenParts[0], tokenParts[1], tokenParts[2]);
    }

    private static object? ConvertJsonValue(JsonElement value)
    {
        return value.ValueKind switch
        {
            JsonValueKind.Object => value.EnumerateObject()
                .ToDictionary(property => property.Name, property => ConvertJsonValue(property.Value)),
            JsonValueKind.Array => value.EnumerateArray()
                .Select(ConvertJsonValue)
                .ToList(),
            JsonValueKind.String => value.GetString(),
            JsonValueKind.Number when value.TryGetInt64(out var integerValue) => integerValue,
            JsonValueKind.Number => value.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            _ => throw new SecurityTokenMalformedException("JWT chứa kiểu JSON không được hỗ trợ.")
        };
    }
}
