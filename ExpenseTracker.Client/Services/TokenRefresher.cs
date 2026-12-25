using System.Net;
using System.Net.Http.Json;
using ExpenseTracker.Shared;

namespace ExpenseTracker.Client.Services;

public class TokenRefresher(HttpClient http, TokenStore tokenStore)
{
    private readonly SemaphoreSlim _lock = new(1,1);

    public async Task<string?> RefreshAsync(string? staleToken)
    {
        await _lock.WaitAsync();
        try
        {
            
            var current = await tokenStore.GetAsync();
            if (current != staleToken) return current;

            var refresh = await tokenStore.GetRefreshAsync();
            if (string.IsNullOrWhiteSpace(refresh)) return null;

            var response = await http.PostAsJsonAsync("api/auth/refresh", new RefreshRequest { RefreshToken = refresh});

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                await tokenStore.RemoveAsync();
                return null;
            }
            response.EnsureSuccessStatusCode();

            var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
            await tokenStore.SetAsync(auth!.Token);
            await tokenStore.SetRefreshAsync(auth.RefreshToken);
            return auth.Token;
        }
        finally
        {
            _lock.Release();
        }

    }
}