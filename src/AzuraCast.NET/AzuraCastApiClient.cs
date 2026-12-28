using System;

using AzuraCast.Api.Account;
using AzuraCast.Api.Admin;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.Stations;

namespace AzuraCast.Api;

/// <inheritdoc cref="IAzuraCastClient"/>
/// <remarks>
/// One area object of each kind is made once, and a station scope on request.
/// </remarks>
internal sealed class AzuraCastApiClient : IAzuraCastClient
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastApiClient"/> class.
    /// </summary>
    /// <param name="context">What every area of the client holds.</param>
    public AzuraCastApiClient(AzuraCastClientContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        Context = context;
        PublicApi = new AzuraCastPublicApi(context);
        Account = new AzuraCastAccountApi(context);
        Admin = new AzuraCastAdminApi(context);
    }

    /// <summary>
    /// Gets what every area of the client holds, so a test can send through the same path as an area.
    /// </summary>
    internal AzuraCastClientContext Context { get; }

    /// <inheritdoc/>
    public IAzuraCastPublicApi PublicApi { get; }

    /// <inheritdoc/>
    public IAzuraCastAccountApi Account { get; }

    /// <inheritdoc/>
    public IAzuraCastAdminApi Admin { get; }

    /// <inheritdoc/>
    public IAzuraCastStation Station(AzuraCastStationRef station)
    {
        ArgumentNullException.ThrowIfNull(station);

        return new AzuraCastStationScope(Context, station);
    }
}
