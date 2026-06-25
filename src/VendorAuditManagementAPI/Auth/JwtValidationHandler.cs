using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;

namespace VendorAuditManagementAPI.Auth;

public sealed class JwtValidationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string AuthenticationScheme = "Bearer";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly JwtOptions _jwtOptions;

    public JwtValidationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IOptions<JwtOptions> jwtOptions)
        : base(options, logger, encoder, clock)
    {
        _jwtOptions = jwtOptions.Value;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.Headers.TryGetValue(HeaderNames.Authorization, out var authorizationValues))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var authorization = authorizationValues.ToString();
        if (!authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var token = authorization["Bearer ".Length..].Trim();
        if (string.IsNullOrWhiteSpace(token))
        {
            return Task.FromResult(AuthenticateResult.Fail("Bearer token is missing."));
        }

        try
        {
            var principal = ValidateToken(token, out var failureReason);
            if (principal is null)
            {
                return Task.FromResult(AuthenticateResult.Fail(failureReason ?? "Invalid token."));
            }

            return Task.FromResult(AuthenticateResult.Success(new AuthenticationTicket(principal, Scheme.Name)));
        }
        catch (Exception ex)
        {
            Logger.LogInformation(ex, "JWT authentication failed.");
            return Task.FromResult(AuthenticateResult.Fail("Invalid token."));
        }
    }

    private ClaimsPrincipal? ValidateToken(string token, out string? failureReason)
    {
        failureReason = null;
        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            failureReason = "Token must have three parts.";
            return null;
        }

        var headerJson = ReadBase64UrlJson(parts[0]);
        var payloadJson = ReadBase64UrlJson(parts[1]);
        var signatureBytes = Base64UrlDecode(parts[2]);

        if (!string.Equals(ReadString(headerJson, "alg"), "HS256", StringComparison.Ordinal))
        {
            failureReason = "Only HS256 tokens are supported.";
            return null;
        }

        if (!string.IsNullOrWhiteSpace(_jwtOptions.Issuer))
        {
            var issuer = ReadString(payloadJson, "iss");
            if (!string.Equals(issuer, _jwtOptions.Issuer, StringComparison.Ordinal))
            {
                failureReason = "Invalid issuer.";
                return null;
            }
        }

        if (!string.IsNullOrWhiteSpace(_jwtOptions.Audience))
        {
            var audience = ReadString(payloadJson, "aud");
            if (!string.Equals(audience, _jwtOptions.Audience, StringComparison.Ordinal))
            {
                failureReason = "Invalid audience.";
                return null;
            }
        }

        if (TryReadUnixTime(payloadJson, "nbf", out var notBefore) && DateTimeOffset.UtcNow < notBefore)
        {
            failureReason = "Token is not active yet.";
            return null;
        }

        if (TryReadUnixTime(payloadJson, "exp", out var expiresAt) && DateTimeOffset.UtcNow >= expiresAt)
        {
            failureReason = "Token has expired.";
            return null;
        }

        var signingKeyBytes = Encoding.UTF8.GetBytes(_jwtOptions.SigningKey);
        using var hmac = new HMACSHA256(signingKeyBytes);
        var signingInput = Encoding.ASCII.GetBytes($"{parts[0]}.{parts[1]}");
        var expectedSignature = hmac.ComputeHash(signingInput);

        if (signatureBytes.Length != expectedSignature.Length || !CryptographicOperations.FixedTimeEquals(signatureBytes, expectedSignature))
        {
            failureReason = "Invalid signature.";
            return null;
        }

        var claims = new List<Claim>();
        foreach (var property in payloadJson.EnumerateObject())
        {
            if (property.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in property.Value.EnumerateArray())
                {
                    if (item.ValueKind == JsonValueKind.String)
                    {
                        claims.Add(new Claim(property.Name, item.GetString() ?? string.Empty));
                    }
                }

                continue;
            }

            if (property.Value.ValueKind == JsonValueKind.String)
            {
                claims.Add(new Claim(property.Name, property.Value.GetString() ?? string.Empty));
            }
            else if (property.Value.ValueKind is JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False)
            {
                claims.Add(new Claim(property.Name, property.Value.ToString()));
            }
        }

        var userName = ReadString(payloadJson, "preferred_username")
            ?? ReadString(payloadJson, "unique_name")
            ?? ReadString(payloadJson, "name")
            ?? ReadString(payloadJson, "sub");

        if (!string.IsNullOrWhiteSpace(userName))
        {
            claims.Add(new Claim(ClaimTypes.Name, userName));
        }

        var identity = new ClaimsIdentity(claims, Scheme.Name, ClaimTypes.Name, ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }

    private static JsonElement ReadBase64UrlJson(string part)
    {
        var bytes = Base64UrlDecode(part);
        return JsonSerializer.Deserialize<JsonElement>(bytes, SerializerOptions);
    }

    private static string? ReadString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property))
        {
            return null;
        }

        return property.ValueKind == JsonValueKind.String ? property.GetString() : property.ToString();
    }

    private static bool TryReadUnixTime(JsonElement element, string propertyName, out DateTimeOffset value)
    {
        value = default;

        if (!element.TryGetProperty(propertyName, out var property))
        {
            return false;
        }

        if (property.ValueKind == JsonValueKind.Number && property.TryGetInt64(out var seconds))
        {
            value = DateTimeOffset.FromUnixTimeSeconds(seconds);
            return true;
        }

        if (property.ValueKind == JsonValueKind.String && long.TryParse(property.GetString(), out var stringSeconds))
        {
            value = DateTimeOffset.FromUnixTimeSeconds(stringSeconds);
            return true;
        }

        return false;
    }

    private static byte[] Base64UrlDecode(string input)
    {
        var padded = input.Replace('-', '+').Replace('_', '/');
        padded = (padded.Length % 4) switch
        {
            2 => padded + "==",
            3 => padded + "=",
            _ => padded
        };

        return Convert.FromBase64String(padded);
    }
}
