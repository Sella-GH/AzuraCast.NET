// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Podcasts;

/// <summary>
/// The body of the request <c language="text">postStationPodcastBatch</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastPodcastBatchRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The action to take with the specified rows.
    /// </summary>
    public AzuraCastPodcastBatchAction? Do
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
    public IReadOnlyList<string>? Episodes
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The new data of each episode, for the action edit.
    /// </summary>
    public IReadOnlyList<JsonElement>? Records
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "do" => _setProperties.IsMarked(0),
            "episodes" => _setProperties.IsMarked(1),
            "records" => _setProperties.IsMarked(2),
            _ => true
        };
}
