using System.Net;
using System.Net.Http.Headers;

namespace SalesInventory.Web.Services;

/// <summary>
/// Adds "Authorization: Bearer &lt;token&gt;" to every request of the "ApiClient" HttpClient,
/// and clears the token when the API answers 401 (expired or disabled account).
/// </summary>
public class AuthMessageHandler(CircuitServicesAccessor circuit) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var tokens = circuit.Services?.GetService<TokenStore>();
        if (tokens?.Token is { } token)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await base.SendAsync(request, ct);

        // Login failures also return 401, but there is no token to clear in that case.
        if (response.StatusCode == HttpStatusCode.Unauthorized && tokens?.Token is not null)
            await tokens.ClearAsync();
        return response;
    }
}
