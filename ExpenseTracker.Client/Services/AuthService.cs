using System.Net;
using System.Net.Http.Json;
using ExpenseTracker.Shared;

namespace ExpenseTracker.Client.Services;

public class AuthService(HttpClient http, TokenStore tokenStore, JwtAuthStateProvider authState)
{
    public async Task<bool> LoginAsync(LoginRequest request)
    {
        var response = await http.PostAsJsonAsync("api/auth/login", request);

        if(response.StatusCode == HttpStatusCode.Unauthorized)
        return false;

        response.EnsureSuccessStatusCode();

        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();
        await tokenStore.SetAsync(auth!.Token);
        await tokenStore.SetRefreshAsync(auth.RefreshToken);
        authState.NotifyChange();
        return true;
    }

    public async Task<List<string>> RegisterAsync(RegisterRequest request)
    {
        var response = await http.PostAsJsonAsync("api/auth/register", request);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        return await response.Content.ReadFromJsonAsync<List<string>>() ?? [];

        response.EnsureSuccessStatusCode();
        return [];
    }

    public async Task LogoutAsync()
    {
        var refresh = await tokenStore.GetRefreshAsync();
        try
        {
            if (!string.IsNullOrWhiteSpace(refresh))
            await http.PostAsJsonAsync("api/auth/logout", new RefreshRequest
            {
                RefreshToken = refresh
            });
        }
        finally
        {
            await tokenStore.RemoveAsync();
            authState.NotifyChange();
        }
    }
}