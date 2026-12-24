using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Public.NowPlaying;
using AzuraCast.Api.Public.Stations;

#pragma warning disable CA1716 // Public is the name of the area in the API's own tags (2026-12-13).
namespace AzuraCast.Api.Public;
#pragma warning restore CA1716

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
        AzuraCastRequestBuilder<AzuraCastNoContent, string> builder = new(PublicOperations.GetOpenApiSpec);
        return await context.SendTextAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStatus")]
    public async Task<AzuraCastSystemStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> builder = new(PublicOperations.GetStatus);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getTime")]
    public async Task<AzuraCastTime> GetTimeAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastTime> builder = new(PublicOperations.GetTime);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
