// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// A value of the AzuraCast API that is <see cref="AzuraCastStationMediaPlaylistRequest"/> or <see cref="long"/>, first used by <c language="text">Api_StationMedia.playlists</c>.
/// </summary>
/// <remarks>
/// The case <see cref="AzuraCastStationMediaPlaylistRequest"/> is read from a JSON object.
/// AzuraCast accepts this case in a request.
/// The case <see cref="long"/> is read from a JSON number.
/// AzuraCast accepts this case in a request and never sends it.
/// </remarks>
[SuppressMessage("Design", "CA1815:Override equals and operator equals on value types", Justification = "The compiler writes the struct of a union, which holds one value of a case, and the API has no use for comparing two of them (2026-12-13).")]
public readonly union AzuraCastStationMediaPlaylistRequestOrInt64(AzuraCastStationMediaPlaylistRequest, long);
