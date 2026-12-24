// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The <c language="text">Api_Account_WebAuthnRegistration</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountWebAuthnRegistration
{
    /// <summary>
    /// The <c language="text">publicKey</c> property of the AzuraCast API.
    /// </summary>
    [JsonPropertyName("publicKey")]
    [JsonConverter(typeof(AzuraCastPhpEmptyArrayDictionaryConverter<JsonElement>))]
    public required IReadOnlyDictionary<string, JsonElement> PublicKey { get; init; }
}
