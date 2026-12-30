---
title: Passkeys
type: guide
summary: Register a passkey for the user of an API key from your own page or app, and list and delete the passkeys of that user.
audience: [agent, human]
covers: [src/AzuraCast.NET/Account/IAzuraCastAccountApi.cs, src/AzuraCast.NET/Account/AzuraCastPasskeyRegistration.cs, src/AzuraCast.NET/Account/AzuraCastAccountWebAuthn*.cs, src/AzuraCast.NET/Account/AzuraCastAccountPasskey.g.cs]
last_reviewed: 2026-12-30
status: current
---

# Passkeys

A passkey lets a user sign in to AzuraCast without a password.
You can register one from your own page or app, for the user that your API key belongs to.

A passkey is bound to the host name of the AzuraCast server.
So only a page on that host or on a subdomain of it can create one, or a native app that is linked to it.

## Start the registration

Ask AzuraCast for the options, and pass them to the authenticator in the browser or the app:

```csharp
using AzuraCast.Api.Account;

AzuraCastPasskeyRegistration registration = await client.Account.GetPasskeyRegistrationAsync(cancellationToken);

AzuraCastAccountWebAuthnRegistration options = registration.Options;
string session = registration.Session;
```

The binary values in the options, such as `challenge` and `user.id`, look like `=?BINARY?B?<base64>?=`.
Decode the base64 between the markers before you give them to the authenticator.

> [!WARNING]
> The session is a secret of the user who started the registration.
> Keep it on your server for that user only, and never log it.

## Finish the registration

Send the answer of the authenticator back, together with the session:

```csharp
using AzuraCast.Api.Account;

public static class Passkeys
{
    public static async Task FinishAsync(IAzuraCastAccountApi account, string session, byte[] clientDataJson, byte[] attestationObject, CancellationToken cancellationToken)
    {
        AzuraCastAccountWebAuthnRegistrationUpdateRequest request = new()
        {
            Name = "My passkey",
            CreateResponse = new AzuraCastAccountWebAuthnAttestationRequest
            {
                ClientDataJSON = Convert.ToBase64String(clientDataJson),
                AttestationObject = Convert.ToBase64String(attestationObject)
            }
        };

        await account.RegisterPasskeyAsync(session, request, cancellationToken);
    }
}
```

Both values are standard base64, and not the URL-safe form that browsers often use.
The session stays valid for 12 hours by default.

## List and delete passkeys

```csharp
using AzuraCast.Api.Account;

foreach (AzuraCastAccountPasskey passkey in await client.Account.ListPasskeysAsync(cancellationToken))
{
    Console.WriteLine($"{passkey.Name}, created {passkey.CreatedAt:d}");
}
```

`DeletePasskeyAsync` takes the `Id` of a passkey and removes it, so the user can no longer sign in with it.
