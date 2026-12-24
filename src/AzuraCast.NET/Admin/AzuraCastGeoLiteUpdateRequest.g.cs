// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The body of the request <c language="text">postGeoLite</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastGeoLiteUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">key</c> property of the AzuraCast API.
    /// </summary>
    public string? Key
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "key" => _setProperties.IsMarked(0),
            _ => true
        };
}
