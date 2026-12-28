using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi.NowPlaying.Live;

namespace AzuraCast.Api.PublicApi.NowPlaying;

/// <inheritdoc cref="IAzuraCastPublicNowPlayingApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastPublicNowPlayingApi(AzuraCastClientContext context) : IAzuraCastPublicNowPlayingApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getAllNowPlaying")]
    public async Task<IReadOnlyList<AzuraCastNowPlaying>> ListAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastNowPlaying>> builder = new(PublicApiNowPlayingOperations.GetAllNowPlaying);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationNowPlaying")]
    public Task<AzuraCastNowPlaying> GetAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return GetCoreAsync(station, cancellationToken);
    }

    private async Task<AzuraCastNowPlaying> GetCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastNowPlaying> builder = new(PublicApiNowPlayingOperations.GetStationNowPlaying);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public Task<Uri> GetArtUriAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return GetArtUriCoreAsync(station, cancellationToken);
    }

    private async Task<Uri> GetArtUriCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicApiNowPlayingOperations.GetStationNowPlayingArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.BuildUriAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStationNowPlayingArt")]
    public Task<AzuraCastDownload> DownloadArtAsync(AzuraCastStationRef station, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(station);

        return DownloadArtCoreAsync(station, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadArtCoreAsync(AzuraCastStationRef station, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(PublicApiNowPlayingOperations.GetStationNowPlayingArt);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        return await context.SendDownloadAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    public IAsyncEnumerable<AzuraCastNowPlayingUpdate> WatchAsync(IReadOnlyCollection<AzuraCastStationRef> stations, CancellationToken cancellationToken = default)
        => WatchAsync(stations, new AzuraCastNowPlayingWatchOptions(), cancellationToken);

    /// <inheritdoc/>
    public IAsyncEnumerable<AzuraCastNowPlayingUpdate> WatchAsync(IReadOnlyCollection<AzuraCastStationRef> stations, AzuraCastNowPlayingWatchOptions options, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stations);
        ArgumentNullException.ThrowIfNull(options);
        if (stations.Count is 0)
            throw new ArgumentException("At least one station is needed.", nameof(stations));

        List<AzuraCastStationRef> checkedStations = [with(stations.Count)];
        foreach (AzuraCastStationRef station in stations)
        {
            checkedStations.Add(station ?? throw new ArgumentException("The stations must not contain null.", nameof(stations)));
        }

        AzuraCastNowPlayingWatcher watcher = new(context, this, options.CreateCopy());
        return watcher.WatchAsync(checkedStations, cancellationToken);
    }
}
