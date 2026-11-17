using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Options;

namespace IP.Verification.Api.Security;

internal enum SessionState { Active, Revoked, Unavailable }

internal sealed class IdentitySessionClient(IHttpClientFactory clients, IOptions<IdentityOptions> options)
{
    public async Task<SessionState> CheckAsync(string token, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, options.Value.SessionEndpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        request.Headers.Accept.Add(new("application/json"));
        request.Headers.CacheControl = new() { NoCache = true, NoStore = true };
        try
        {
            using var client = clients.CreateClient("IdentitySession");
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            return response.StatusCode switch
            {
                HttpStatusCode.NoContent => SessionState.Active,
                HttpStatusCode.Unauthorized => SessionState.Revoked,
                _ => SessionState.Unavailable
            };
        }
        catch (HttpRequestException) { return SessionState.Unavailable; }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return SessionState.Unavailable;
        }
    }
}
