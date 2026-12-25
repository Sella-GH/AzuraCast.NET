// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Account;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Account_TwoFactorRegistration</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAccountTwoFactorUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The TOTP secret of 64 characters.
    /// </summary>
    /// <remarks>
    /// The server creates one when it is missing.
    /// </remarks>
    public string? Secret
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// A one-time code made with the secret.
    /// </summary>
    /// <remarks>
    /// The server stores the secret when the code is valid.
    /// </remarks>
    public string? Otp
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
            "secret" => _setProperties.IsMarked(0),
            "otp" => _setProperties.IsMarked(1),
            _ => true
        };

    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "The compiler calls it on the record with a builder, and a record with nothing but secrets writes nothing (2026-12-25).")]
    [SuppressMessage("Design", "MA0038:Make method static", Justification = "The compiler calls it on the record with a builder, and a record with nothing but secrets writes nothing (2026-12-25).")]
    [SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "The compiler calls it on the record with a builder, and a record with nothing but secrets writes nothing (2026-12-25).")]
    private bool PrintMembers(StringBuilder builder)
        => false;
}
