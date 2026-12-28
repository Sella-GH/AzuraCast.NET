using System.Diagnostics.CodeAnalysis;

using AzuraCast.Api.Account;
using AzuraCast.Api.Admin;
using AzuraCast.Api.Public;
using AzuraCast.Api.Stations;

namespace AzuraCast.Api;

/// <summary>
/// The root of the API of one AzuraCast installation, or of the installations that a resolver supplies: the public API, the account of the key, the administration and the stations.
/// </summary>
/// <remarks>
/// Each area is an interface of its own, so a test fakes only the areas that the code under test uses.
/// A client that the library makes, and every area that it hands out, can be used by several threads at once.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/call-the-api.html">Call the API</seealso>
public interface IAzuraCastClient
{
    /// <summary>
    /// Gets the public API, which needs no key.
    /// </summary>
    [SuppressMessage("Naming", "CA1716:Identifiers should not match keywords", Justification = "Public is the name of the area in the API's own tags (2026-12-13).")]
    public IAzuraCastPublicApi Public { get; }

    /// <summary>
    /// Gets the account of the user that the API key belongs to.
    /// </summary>
    public IAzuraCastAccountApi Account { get; }

    /// <summary>
    /// Gets the administration of the installation.
    /// </summary>
    public IAzuraCastAdminApi Admin { get; }

    /// <summary>
    /// Gets the API of one station.
    /// </summary>
    /// <param name="station">The station, by its ID or its short name.</param>
    /// <returns>The station scope, which is cheap to get again.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="station"/> is <see langword="null"/>.</exception>
    public IAzuraCastStation Station(AzuraCastStationRef station);
}
