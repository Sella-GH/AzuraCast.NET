// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.CustomFields;

/// <summary>
/// The body of a request that updates a <c language="text">CustomField</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastCustomFieldUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The programmatic name for the field.
    /// </summary>
    /// <remarks>
    /// Can be auto-generated from the full name.
    /// </remarks>
    public string? ShortName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The media file tag this field is read from on import and written back to when the media is saved.
    /// </summary>
    public string? AutoAssign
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
            "short_name" => _setProperties.IsMarked(1),
            "auto_assign" => _setProperties.IsMarked(2),
            _ => true
        };
}
