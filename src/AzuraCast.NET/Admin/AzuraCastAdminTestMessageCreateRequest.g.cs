// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The body of a request that creates a <c language="text">Api_Admin_TestMessage</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminTestMessageCreateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The address that receives the test message.
    /// </summary>
    public required string Email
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
            "email" => _setProperties.IsMarked(0),
            _ => true
        };
}
