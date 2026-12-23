using Microsoft.JSInterop;

namespace ExpenseTracker.Client.Services;

public class TokenStore(IJSRuntime js)
{
    private const string key = "authToken";

    public ValueTask<string?> GetAsync() => js.InvokeAsync<string?>("localStorage.getItem", key);

    public ValueTask SetAsync(string token) => js.InvokeVoidAsync("localStorage.setItem", key, token);

    public ValueTask RemoveAsync() => js.InvokeVoidAsync("localStorage.removeItem", key);
}