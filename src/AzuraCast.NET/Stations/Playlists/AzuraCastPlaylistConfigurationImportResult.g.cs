// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Playlists;

/// <summary>
/// The <c language="text">Api_PlaylistConfigurationImportResult</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPlaylistConfigurationImportResult
{
    /// <summary>
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public required bool Success { get; init; }

    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Changes saved successfully.</example>
    public required string Message { get; init; }

    /// <summary>
    /// The <c language="text">formatted_message</c> property of the AzuraCast API.
    /// </summary>
    /// <example>&lt;b&gt;Changes saved successfully.&lt;/b&gt;</example>
    public required string FormattedMessage { get; init; }

    /// <summary>
    /// The <c language="text">playlists_created</c> property of the AzuraCast API.
    /// </summary>
    /// <example>3</example>
    public long PlaylistsCreated { get; init; }

    /// <summary>
    /// The <c language="text">media_relinked</c> property of the AzuraCast API.
    /// </summary>
    /// <example>10</example>
    public long MediaRelinked { get; init; }

    /// <summary>
    /// The <c language="text">media_generated</c> property of the AzuraCast API.
    /// </summary>
    /// <example>2</example>
    public long MediaGenerated { get; init; }

    /// <summary>
    /// The <c language="text">members_created</c> property of the AzuraCast API.
    /// </summary>
    /// <example>1</example>
    public long MembersCreated { get; init; }

    /// <summary>
    /// The <c language="text">warnings</c> property of the AzuraCast API.
    /// </summary>
    public IReadOnlyList<string> Warnings
    {
        get;
        init => field = value ?? [];
    } = [];
}
