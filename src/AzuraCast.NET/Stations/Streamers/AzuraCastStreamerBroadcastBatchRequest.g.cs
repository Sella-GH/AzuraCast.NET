// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Streamers;

/// <summary>
/// The body of the request <c language="text">postStationStreamerBroadcastsBatch</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStreamerBroadcastBatchRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The action to take with the specified rows.
    /// </summary>
    public string? Do
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The IDs to perform batch actions on.
    /// </summary>
    public IReadOnlyList<long>? Rows
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "do" => _setProperties.IsMarked(0),
            "rows" => _setProperties.IsMarked(1),
            _ => true
        };
}
