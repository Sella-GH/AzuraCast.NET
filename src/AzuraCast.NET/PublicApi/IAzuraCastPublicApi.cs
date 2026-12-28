using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.PublicApi.Stations;

namespace AzuraCast.Api.PublicApi;

/// <summary>
/// The public API of an installation, which answers without a key: its status, its time, its stations and what they play.
/// </summary>
public interface IAzuraCastPublicApi
{
    /// <summary>
    /// Gets the public data of the stations: their details, schedules, podcasts, on-demand tracks, song requests and art.
    /// </summary>
    public IAzuraCastPublicStationsApi Stations { get; }

    /// <summary>
    /// Gets what the stations are playing now.
    /// </summary>
    public IAzuraCastPublicNowPlayingApi NowPlaying { get; }

    /// <summary>
    /// Gets the OpenAPI document of the installation as YAML text.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The document.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error or gave no answer.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<string> GetOpenApiSpecAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks that the API of the installation is active.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The status, whose <see cref="AzuraCastSystemStatus.Online"/> says that the installation is online.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<AzuraCastSystemStatus> GetStatusAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the current time of the server in several formats.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The time.</returns>
    /// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    /// <remarks>
    /// Needs no key.
    /// </remarks>
    public Task<AzuraCastTime> GetTimeAsync(CancellationToken cancellationToken = default);
}
