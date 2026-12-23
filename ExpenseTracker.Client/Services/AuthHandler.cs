using System.Net.Http.Headers;
using System.Net;

namespace ExpenseTracker.Client.Services;

public class AuthHandler(TokenStore tokenStore, JwtAuthStateProvider authState) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken
    )
    {
        var token = await tokenStore.GetAsync();

        if(!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }

        var response = await base.SendAsync(request, cancellationToken);

        if(response.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrWhiteSpace(token))
        {
            await tokenStore.RemoveAsync();
            authState.NotifyChange();
        }

        return response;


    }
}