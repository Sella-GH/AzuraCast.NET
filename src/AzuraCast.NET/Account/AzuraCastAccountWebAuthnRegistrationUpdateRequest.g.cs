// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Account_WebAuthnRegister</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountWebAuthnRegistrationUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The name of the passkey, which the server sets to New Passkey when it is left out.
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
    /// The <c language="text">createResponse</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("createResponse")]
    public required AzuraCastAccountWebAuthnAttestationRequest CreateResponse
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
            "name" => _setProperties.IsMarked(0),
            "createResponse" => _setProperties.IsMarked(1),
            _ => true
        };
}
