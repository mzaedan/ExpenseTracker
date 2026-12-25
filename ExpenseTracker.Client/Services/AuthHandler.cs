using System.Net;
using System.Net.Http.Headers;

namespace ExpenseTracker.Client.Services;

public class AuthHandler(TokenStore tokenStore, JwtAuthStateProvider authState, TokenRefresher refresher)
    : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await tokenStore.GetAsync();

        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Simpan body di memori supaya bisa dikirim ulang
        if (request.Content is not null)
            await request.Content.LoadIntoBufferAsync();

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized || string.IsNullOrWhiteSpace(token))
            return response;

        var newToken = await refresher.RefreshAsync(token);
        if (newToken is null)
        {
            authState.NotifyChange();
            return response;
        }

        // HttpRequestMessage tidak boleh dikirim dua kali, jadi buat salinan
        var retry = new HttpRequestMessage(request.Method, request.RequestUri) { Content = request.Content };
        foreach (var header in request.Headers)
            retry.Headers.TryAddWithoutValidation(header.Key, header.Value);
        retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);

        response.Dispose();
        return await base.SendAsync(retry, cancellationToken);
    }
}