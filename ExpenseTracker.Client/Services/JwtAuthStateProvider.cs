using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace ExpenseTracker.Client.Services;

public class JwtAuthStateProvider(TokenStore tokenStore, TokenRefresher refresher) : AuthenticationStateProvider
{
    private static readonly AuthenticationState Anonymous = 
    new(new ClaimsPrincipal(new ClaimsIdentity()));

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await tokenStore.GetAsync();
        var claims = string.IsNullOrWhiteSpace(token) ? null : ParseClaims(token);

        if (claims is null || IsExpired(claims))
        {
            try
            {
                token = await refresher.RefreshAsync(token);
            }
            catch (HttpRequestException)
            {
                return Anonymous; // API mati: token tetap disimpan
            }

            claims = token is null ? null : ParseClaims(token);
            if (claims is null) return Anonymous;
        }

        var identity = new ClaimsIdentity(claims, "jwt", ClaimTypes.Email, ClaimTypes.Role);

        return new AuthenticationState(new ClaimsPrincipal(identity));
       
    }

    public void NotifyChange() => 
    NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());

    // JWT = header.payload.signature, claim ada di bagian payload (Base64Url)

    private static List<Claim>? ParseClaims(string token)
    {
        try
        {
            var payload = token.Split('.')[1].Replace('-', '+').Replace('_', '/');

            payload = payload.PadRight(payload.Length + (4 - payload.Length % 4) % 4, '=');

            var values = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(
                Convert.FromBase64String(payload));

            return values?.Select(p => new Claim(p.Key, p.Value.ToString())).ToList();
        }
        catch (Exception ex) when (ex is IndexOutOfRangeException or FormatException or JsonException)
        {
            return null;
        }
    }

    private static bool IsExpired(List<Claim> claims)
    {
        var exp = claims.FirstOrDefault(c => c.Type == "exp")?.Value;

        return !long.TryParse(exp, out var seconds)
        || DateTimeOffset.FromUnixTimeSeconds(seconds) <= DateTimeOffset.UtcNow;
    }
}
