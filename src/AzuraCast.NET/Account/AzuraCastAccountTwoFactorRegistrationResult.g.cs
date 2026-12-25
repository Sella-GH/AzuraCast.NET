// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace AzuraCast.Api.Account;

/// <summary>
/// The <c language="text">Api_Account_TwoFactorRegistrationResult</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountTwoFactorRegistrationResult
{
    /// <summary>
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    public string Message
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The <c language="text">formatted_message</c> property of the AzuraCast API.
    /// </summary>
    public string FormattedMessage
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The TOTP secret of 64 characters, present when the request carried no one-time code.
    /// </summary>
    public string Secret
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// The provisioning URI of the secret, for a QR code, present when the request carried no one-time code.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string TotpUri
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"Success = {Success}");
        builder.Append(CultureInfo.CurrentCulture, $", Message = {Message}");
        builder.Append(CultureInfo.CurrentCulture, $", FormattedMessage = {FormattedMessage}");
        return true;
    }
}
