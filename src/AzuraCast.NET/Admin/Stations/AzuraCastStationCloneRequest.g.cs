// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Stations;

/// <summary>
/// The body of the request <c language="text">postAdminStationsClone</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStationCloneRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The name of the newly cloned station.
    /// </summary>
    public string? Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The description of the newly cloned station.
    /// </summary>
    public string? Description
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// Which parts of the original station to clone.
    /// </summary>
    [JsonPropertyName("clone")]
    public IReadOnlyList<AzuraCastStationClonePart>? Parts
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
            "name" => _setProperties.IsMarked(0),
            "description" => _setProperties.IsMarked(1),
            "clone" => _setProperties.IsMarked(2),
            _ => true
        };
}
