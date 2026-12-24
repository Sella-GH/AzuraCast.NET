using System;
using System.Globalization;

using AzuraCast.Api.Http;

namespace AzuraCast.Api;

/// <summary>
/// A station of an installation, named by its ID or by its short name, as the API accepts either in a path.
/// </summary>
/// <remarks>
/// A <see cref="long"/> or a <see cref="string"/> converts to it, so a method that takes a station accepts <c language="text">42</c> and <c language="text">"my_radio"</c> alike.
/// </remarks>
public sealed record class AzuraCastStationRef
{
    private AzuraCastStationRef(long? id, string? shortName)
    {
        Id = id;
        ShortName = shortName;
    }

    /// <summary>
    /// Gets the ID of the station, or <see langword="null"/> when the station is named by its short name.
    /// </summary>
    public long? Id { get; }

    /// <summary>
    /// Gets the short name of the station, or <see langword="null"/> when the station is named by its ID.
    /// </summary>
    public string? ShortName { get; }

    /// <summary>
    /// Gets the value that the station takes in a path: its ID in invariant digits, or its short name.
    /// </summary>
    internal string PathValue
        => ShortName ?? Id!.Value.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// Converts the ID of a station to a reference.
    /// </summary>
    /// <param name="id">The ID of the station, greater than zero.</param>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="id"/> is zero or less.</exception>
    public static implicit operator AzuraCastStationRef(long id)
        => FromInt64(id);

    /// <summary>
    /// Converts the short name of a station to a reference.
    /// </summary>
    /// <param name="shortName">The short name of the station.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="shortName"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="shortName"/> is empty, white space or a dot segment.</exception>
    public static implicit operator AzuraCastStationRef(string shortName)
        => FromString(shortName);

    /// <summary>
    /// Creates a reference from the ID of a station.
    /// </summary>
    /// <param name="id">The ID of the station, greater than zero.</param>
    /// <returns>The reference.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="id"/> is zero or less.</exception>
    public static AzuraCastStationRef FromInt64(long id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);

        return new AzuraCastStationRef(id, shortName: null);
    }

    /// <summary>
    /// Creates a reference from the short name of a station.
    /// </summary>
    /// <param name="shortName">The short name of the station.</param>
    /// <returns>The reference.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="shortName"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="shortName"/> is empty, white space or a dot segment.</exception>
    public static AzuraCastStationRef FromString(string shortName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(shortName);
        AzuraCastPathArgument.ThrowIfInvalid(shortName);

        return new AzuraCastStationRef(id: null, shortName);
    }
}
