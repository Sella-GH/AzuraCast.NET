// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Account;

/// <summary>
/// The <c language="text">Api_Account_MeRole</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountMeRole
{
    /// <summary>
    /// The <c language="text">id</c> property of the AzuraCast API.
    /// </summary>
    public required long Id { get; init; }

    /// <summary>
    /// The <c language="text">name</c> property of the AzuraCast API.
    /// </summary>
    public required string Name { get; init; }
}
