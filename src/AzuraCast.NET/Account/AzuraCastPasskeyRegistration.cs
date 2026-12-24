using System.Text;

namespace AzuraCast.Api.Account;

/// <summary>
/// The start of a passkey registration: the options for the authenticator and the session of the server that holds their challenge.
/// </summary>
/// <remarks>
/// <see cref="IAzuraCastAccountApi.GetPasskeyRegistrationAsync"/> returns it, and <see cref="IAzuraCastAccountApi.RegisterPasskeyAsync"/> takes its <see cref="Session"/> with the answer of the authenticator.
/// <see cref="ToString"/> never shows the session.
/// </remarks>
public sealed record class AzuraCastPasskeyRegistration
{
    /// <summary>
    /// Gets the options that the authenticator needs to create the passkey.
    /// </summary>
    public required AzuraCastAccountWebAuthnRegistration Options { get; init; }

    /// <summary>
    /// Gets the session of the server that holds the challenge of the options, as the value of its cookie without the name of the cookie.
    /// </summary>
    /// <remarks>
    /// It is a secret, so never log it.
    /// </remarks>
    public required string Session { get; init; }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(nameof(Options)).Append(" = ").Append(Options);
        builder.Append(", ").Append(nameof(Session)).Append(" = hidden");
        return true;
    }
}
