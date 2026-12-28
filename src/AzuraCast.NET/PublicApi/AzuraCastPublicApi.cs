using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.PublicApi.Stations;

namespace AzuraCast.Api.PublicApi;

/// <inheritdoc cref="IAzuraCastPublicApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastPublicApi(AzuraCastClientContext context) : IAzuraCastPublicApi
{
    /// <inheritdoc/>
    public IAzuraCastPublicStationsApi Stations { get; } = new AzuraCastPublicStationsApi(context);

    /// <inheritdoc/>
    public IAzuraCastPublicNowPlayingApi NowPlaying { get; } = new AzuraCastPublicNowPlayingApi(context);

    /// <inheritdoc/>
    [AzuraCastOperation("getOpenApiSpec")]
    public async Task<string> GetOpenApiSpecAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, string> builder = new(PublicApiOperations.GetOpenApiSpec);
        return await context.SendTextAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStatus")]
    public async Task<AzuraCastSystemStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> builder = new(PublicApiOperations.GetStatus);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getTime")]
    public async Task<AzuraCastTime> GetTimeAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastTime> builder = new(PublicApiOperations.GetTime);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
