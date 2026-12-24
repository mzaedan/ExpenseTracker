using Microsoft.JSInterop;

namespace ExpenseTracker.Client.Services;

public class TokenStore(IJSRuntime js)
{
    private const string key = "authToken";
    private const string refreshKey = "refreshToken";

    public ValueTask<string?> GetAsync() => js.InvokeAsync<string?>("localStorage.getItem", key);

    public ValueTask SetAsync(string token) => js.InvokeVoidAsync("localStorage.setItem", key, token);

    public ValueTask<string?> GetRefreshAsync() => js.InvokeAsync<string?>("localStorage.getItem", refreshKey);

    public ValueTask SetRefreshAsync(string token) => js.InvokeVoidAsync("localStorage.setItem", refreshKey, token);

    // Hapus keduanya: kalau refresh token tertinggal, sesi masih bisa dihidupkan lagi
    public async ValueTask RemoveAsync()
    {
        await js.InvokeVoidAsync("localStorage.removeItem", key);
        await js.InvokeVoidAsync("localStorage.removeItem", refreshKey);
    }
}