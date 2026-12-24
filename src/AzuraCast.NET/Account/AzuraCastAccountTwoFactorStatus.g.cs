// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api.Account;

/// <summary>
/// The <c language="text">Api_Account_TwoFactorStatus</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountTwoFactorStatus
{
    /// <summary>
    /// The current two-factor status for this account.
    /// </summary>
    public required bool TwoFactorEnabled { get; init; }
}
