// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The <c language="text">Api_Account_WebAuthnAttestation</c> schema of the AzuraCast API.
/// </summary>
/// <remarks>
/// This is the request form.
/// </remarks>
public sealed record class AzuraCastAccountWebAuthnAttestationRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The client data of the credential, base64 encoded.
    /// </summary>
    [JsonPropertyName("clientDataJSON")]
    public required string ClientDataJSON
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// The attestation object of the credential, base64 encoded.
    /// </summary>
    [JsonPropertyName("attestationObject")]
    public required string AttestationObject
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// The transports of the authenticator, which the server ignores.
    /// </summary>
    public IReadOnlyList<string>? Transports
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
            "clientDataJSON" => _setProperties.IsMarked(0),
            "attestationObject" => _setProperties.IsMarked(1),
            "transports" => _setProperties.IsMarked(2),
            _ => true
        };

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Transports = {Transports}");
        return true;
    }
}
