// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The <c language="text">Api_GenericBatchResult</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastGenericBatchResult
{
    /// <summary>
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    public required bool Success { get; init; }

    /// <summary>
    /// The <c language="text">errors</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<string> Errors { get; init; }

    /// <summary>
    /// The <c language="text">records</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastGenericBatchResultRecord> Records { get; init; }
}
