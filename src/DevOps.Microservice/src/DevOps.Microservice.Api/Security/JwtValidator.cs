using System.Security.Cryptography;
using System.Text.Json;

namespace DevOps.Microservice.Api.Security;

public sealed class JwtValidator(DevOpsSecurityOptions securityOptions)
{
    public JwtValidationResult Validate(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return JwtValidationResult.Invalid;
        }

        try
        {
            token = token.Trim();
            var segments = token.Split('.');
            if (segments.Length != 3)
            {
                return JwtValidationResult.Invalid;
            }

            var signingInput = $"{segments[0]}.{segments[1]}";
            var expectedSignature = JwtFactory.Sign(signingInput, securityOptions.JwtSecret);
            if (!CryptographicComparer.FixedTimeEquals(segments[2], expectedSignature))
            {
                return JwtValidationResult.Invalid;
            }

            using var header = ParseJson(segments[0]);
            if (!header.RootElement.TryGetProperty("alg", out var algorithm) ||
                algorithm.GetString() != "HS256")
            {
                return JwtValidationResult.Invalid;
            }

            using var payload = ParseJson(segments[1]);
            if (!payload.RootElement.TryGetProperty("jti", out var jwtIdElement) ||
                !payload.RootElement.TryGetProperty("exp", out var expiresAtElement))
            {
                return JwtValidationResult.Invalid;
            }

            var jwtId = jwtIdElement.GetString();
            if (string.IsNullOrWhiteSpace(jwtId) ||
                !expiresAtElement.TryGetInt64(out var expiresAtUnixSeconds))
            {
                return JwtValidationResult.Invalid;
            }

            var expiresAt = DateTimeOffset.FromUnixTimeSeconds(expiresAtUnixSeconds);
            if (expiresAt <= DateTimeOffset.UtcNow)
            {
                return JwtValidationResult.Invalid;
            }

            return new JwtValidationResult(true, jwtId, expiresAt);
        }
        catch (FormatException)
        {
            return JwtValidationResult.Invalid;
        }
        catch (JsonException)
        {
            return JwtValidationResult.Invalid;
        }
        catch (CryptographicException)
        {
            return JwtValidationResult.Invalid;
        }
    }

    private static JsonDocument ParseJson(string base64Url)
    {
        var bytes = Base64UrlDecode(base64Url);
        return JsonDocument.Parse(bytes);
    }

    private static byte[] Base64UrlDecode(string value)
    {
        var base64 = value.Replace('-', '+').Replace('_', '/');
        var padding = base64.Length % 4;
        if (padding > 0)
        {
            base64 = base64.PadRight(base64.Length + 4 - padding, '=');
        }

        return Convert.FromBase64String(base64);
    }
}
