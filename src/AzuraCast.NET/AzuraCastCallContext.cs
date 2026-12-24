using AzuraCast.Api.Operations;

namespace AzuraCast.Api;

/// <summary>
/// What a call of a client is about, which an <see cref="IAzuraCastConnectionResolver"/> gets to choose the connection, such as a station key or an admin key.
/// </summary>
public sealed record class AzuraCastCallContext
{
    /// <summary>
    /// Gets the area of the API that the call belongs to.
    /// </summary>
    public required AzuraCastOperationScope Scope { get; init; }

    /// <summary>
    /// Gets the station of the call, or <see langword="null"/> when the call belongs to no station.
    /// </summary>
    /// <remarks>
    /// A call of the administration has none, also when it takes a station as an argument.
    /// </remarks>
    public AzuraCastStationRef? Station { get; init; }
}
