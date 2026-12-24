using System;
using System.Text;

using AzuraCast.Api.Http;
using AzuraCast.Api.Stations.HlsStreams;
using AzuraCast.Api.Stations.MountPoints;

namespace AzuraCast.Api.Stations;

/// <summary>
/// Builds the public addresses of a station, which are no API calls: the stream of a mount point, the playlists of the HLS streams and the public player.
/// </summary>
/// <remarks>
/// The builders send no request and do not check that the address exists.
/// The station is told by its short name, the part of the address that AzuraCast writes for it, so a station that the caller knows only by its ID has to be asked for its short name first.
/// </remarks>
public static class AzuraCastStationUrls
{
    /// <summary>
    /// Gets the address that listeners tune in to for a mount point.
    /// </summary>
    /// <param name="baseAddress">The address of the AzuraCast server, as the connection has it.</param>
    /// <param name="stationShortName">The short name of the station.</param>
    /// <param name="mount">The mount point.</param>
    /// <returns>The custom listen address of the mount point when it is an http or https address, otherwise the address that the server writes for the mount point.</returns>
    /// <exception cref="System.ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The base address is not absolute or carries an IPv6 zone ID, the short name is empty, white space or a dot segment, or the name of the mount point holds a dot segment.</exception>
    public static Uri GetListenUri(Uri baseAddress, string stationShortName, AzuraCastStationMount mount)
    {
        ArgumentNullException.ThrowIfNull(baseAddress);
        ThrowIfInvalid(baseAddress, stationShortName);
        ArgumentNullException.ThrowIfNull(mount);

        return (Uri.TryCreate(mount.CustomListenUrl, UriKind.Absolute, out Uri? custom) && (string.Equals(custom.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal) || string.Equals(custom.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal)))
            ? custom
            : Create(baseAddress, stationShortName, "listen", mount.Name.Trim('/'), nameof(mount));
    }

    /// <summary>
    /// Gets the address of the master playlist of the HLS streams of a station, which lists all of them.
    /// </summary>
    /// <param name="baseAddress">The address of the AzuraCast server, as the connection has it.</param>
    /// <param name="stationShortName">The short name of the station.</param>
    /// <returns>The address of the master playlist.</returns>
    /// <exception cref="System.ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The base address is not absolute or carries an IPv6 zone ID, or the short name is empty, white space or a dot segment.</exception>
    public static Uri GetHlsMasterPlaylistUri(Uri baseAddress, string stationShortName)
        => Create(baseAddress, stationShortName, "hls", "live.m3u8", nameof(stationShortName));

    /// <summary>
    /// Gets the address of the playlist of one HLS stream.
    /// </summary>
    /// <param name="baseAddress">The address of the AzuraCast server, as the connection has it.</param>
    /// <param name="stationShortName">The short name of the station.</param>
    /// <param name="stream">The HLS stream.</param>
    /// <returns>The address of the playlist of the stream.</returns>
    /// <exception cref="System.ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The base address is not absolute or carries an IPv6 zone ID, the short name is empty, white space or a dot segment, or the name of the stream holds a dot segment.</exception>
    public static Uri GetHlsStreamUri(Uri baseAddress, string stationShortName, AzuraCastStationHlsStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        return Create(baseAddress, stationShortName, "hls", stream.Name + ".m3u8", nameof(stream));
    }

    /// <summary>
    /// Gets the address of the public player page of a station.
    /// </summary>
    /// <param name="baseAddress">The address of the AzuraCast server, as the connection has it.</param>
    /// <param name="stationShortName">The short name of the station.</param>
    /// <returns>The address of the public player.</returns>
    /// <exception cref="System.ArgumentNullException">An argument is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The base address is not absolute or carries an IPv6 zone ID, or the short name is empty, white space or a dot segment.</exception>
    public static Uri GetPublicPlayerUri(Uri baseAddress, string stationShortName)
        => Create(baseAddress, stationShortName, "public", file: null, nameof(stationShortName));

    private static void ThrowIfInvalid(Uri baseAddress, string stationShortName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(stationShortName);
        if (AzuraCastPathArgument.IsDotSegment(stationShortName))
            throw new ArgumentException("The short name must not be a dot segment, because the address would leave the station's path.", nameof(stationShortName));

        if (!baseAddress.IsAbsoluteUri)
            throw new ArgumentException("The base address must be absolute.", nameof(baseAddress));

        AzuraCastConnection.ThrowIfZoneId(baseAddress, nameof(baseAddress));
    }

    private static Uri Create(Uri baseAddress, string stationShortName, string area, string? file, string fileParameter)
    {
        ArgumentNullException.ThrowIfNull(baseAddress);
        ThrowIfInvalid(baseAddress, stationShortName);

        StringBuilder builder = new(baseAddress.GetLeftPart(UriPartial.Path));
        if (builder[^1] is not '/')
            builder.Append('/');

        builder.Append(area).Append('/').Append(Uri.EscapeDataString(stationShortName));
        if (file is not null)
        {
            foreach (string segment in file.Split(separator: '/'))
            {
                if (AzuraCastPathArgument.IsDotSegment(segment))
                    throw new ArgumentException("A name in a public address must not be a dot segment, because it would leave the station's path.", fileParameter);

                builder.Append('/').Append(Uri.EscapeDataString(segment));
            }
        }

        return new Uri(builder.ToString(), UriKind.Absolute);
    }
}
