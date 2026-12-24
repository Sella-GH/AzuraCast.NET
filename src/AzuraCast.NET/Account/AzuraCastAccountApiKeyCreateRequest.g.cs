// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The body of the request <c language="text">addMyApiKey</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountApiKeyCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// A comment that tells the key from the other keys of the user.
    /// </summary>
    public string? Comment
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
            "comment" => _setProperties.IsMarked(0),
            _ => true
        };
}
