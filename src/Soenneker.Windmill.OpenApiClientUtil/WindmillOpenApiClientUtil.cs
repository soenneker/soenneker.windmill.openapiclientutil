using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Windmill.HttpClients.Abstract;
using Soenneker.Windmill.OpenApiClientUtil.Abstract;
using Soenneker.Windmill.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Windmill.OpenApiClientUtil;

/// <inheritdoc cref="IWindmillOpenApiClientUtil" />
public sealed class WindmillOpenApiClientUtil : IWindmillOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<WindmillOpenApiClient> _client;

    public WindmillOpenApiClientUtil(IWindmillOpenApiHttpClient httpClientProvider)
    {
        _client = new AsyncSingleton<WindmillOpenApiClient>(httpClientProvider, static async (state, token) =>
        {
            var clientProvider = (IWindmillOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

            return new WindmillOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<WindmillOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
