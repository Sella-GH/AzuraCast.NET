---
title: Create and store an API key
type: guide
summary: Create an API key in AzuraCast, keep it in user secrets or the environment, and learn what it may do, where the library sends it, how it is kept out of logs and which exception a wrong key gives.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCastConnection.cs, src/AzuraCast.NET/Http/AzuraCastApiKeyHandler.cs, src/AzuraCast.NET/Http/AzuraCastOrigin.cs, src/AzuraCast.NET/Account/IAzuraCastAccountApi.cs, src/AzuraCast.NET/Errors/AzuraCastErrorMapper.cs, src/AzuraCast.NET/Http/AzuraCastRedirectFollower.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs, src/AzuraCast.NET/Admin/IAzuraCastAdminApi.cs]
last_reviewed: 2026-12-24
status: current
---

# Create and store an API key

Use this guide to create a key, to keep it out of source control and to know what the library does with it.
An API key lets your application act in AzuraCast with the permissions of one user.

## Before you start

- A user of the AzuraCast installation whose permissions the calls should have.
  For an application, make a user of its own with only the roles that its calls need.
- A project that registers the installation ([Connect to an AzuraCast installation](connect-to-an-installation.md)).
- The calls of `client.PublicApi` need no key and send none, so a wrong key does not break them.
  Every call of the account, the administration and a station needs a key, also the art and the media of a podcast, which the document of AzuraCast lists as public.

## Steps

### Create the key in the web interface

Sign in to AzuraCast as the user, open the page My Account (its address is `/profile`), find the section API Keys and choose Add API Key.
Enter a comment that names the application.

> [!WARNING]
> AzuraCast shows a new key once and cannot show it again.
> Copy it before you leave the dialogue, and create a new key when you lost it.

A key is a 16-character ID, a colon and a 32-character verifier, all hexadecimal (`<api key>` in this guide).

### Create further keys from code

When the user has a key already, create more from code with that key:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Account;

AzuraCastAccountNewApiKey created = await client.Account.CreateApiKeyAsync(new AzuraCastAccountApiKeyCreateRequest { Comment = "Radio app" }, cancellationToken);
```

> [!WARNING]
> Never log the key that `CreateApiKeyAsync` returns, and never serialise the object into a log.
> [`AzuraCastAccountNewApiKey.Key`](xref:AzuraCast.Api.AzuraCastAccountNewApiKey.Key) is the only time the server shows the whole key.
> `ToString()` of the object leaves the key out, but its JSON holds it.

- `client.Account.ListApiKeysAsync` lists the keys with their IDs and comments but never the secret part, and `DeleteApiKeyAsync` with an ID revokes one.
- `client.Admin.CreateApiKeyAsync` with the key of an administrator makes a key for any user, given by ID or e-mail address, also the first one.

### Keep the key out of source control

During development, store it in the user secrets of the project, under the same path as the section of the registration:

```bash
dotnet user-secrets init --project <project>
dotnet user-secrets set "AzuraCast:Main:ApiKey" "<api key>" --project <project>
```

- The generic host reads user secrets in the `Development` environment only, so set `DOTNET_ENVIRONMENT` to `Development` on your machine, or in an ASP.NET Core application `ASPNETCORE_ENVIRONMENT`.
  The store is a file in your user profile and is not encrypted.

Elsewhere use an environment variable.
A double underscore stands for the colon of the path:

# [Bash](#tab/bash)

```bash
export AzuraCast__Main__ApiKey='<api key>'
```

# [PowerShell](#tab/powershell)

```powershell
$env:AzuraCast__Main__ApiKey = '<api key>'
```

---

- When both are set, the environment variable wins, because the host reads it after the user secrets.
- In production use the secret store of your platform, mapped to the same path by a configuration provider, and never a file of the repository.
- A run-time connection, an [`AzuraCastConnection`](xref:AzuraCast.Api.AzuraCastConnection), takes the key as the second argument of its constructor: `new AzuraCastConnection(address, apiKey)`.

### Know the rules of the key

- A key is printable ASCII without a space, and not empty.
  Anything else is refused where it is assigned or bound, with a message that does not repeat the key.
- A key that changes in the configuration while the host runs applies to the next call.
- The key travels only in the `X-API-Key` header, never in a URL or a body, and only to the origin of its connection (scheme, host and port).
  A request to another origin goes without it and logs the warning 1003.
  Redirects are off, so a server cannot send the key on, and a download follows a redirect to its own origin only, without the key.
- `AzuraCastConnection.ToString()`, every exception message and every log record at `Debug` and above leave the key out.
  `Trace` shows it only while `LogSensitiveData` is on, which is for development ([Log the calls](log-the-calls.md)).

### Know what the key may do and what a failure looks like

The key acts with the permissions of its user, as the page My Account says.
Each method says in its documentation which permission it needs, such as `manage station broadcasting`:

| Situation | Exception | What the server answered |
|---|---|---|
| The call needs a key and the connection has none, or the key is wrong | [`AzuraCastAuthenticationException`](xref:AzuraCast.Api.Errors.AzuraCastAuthenticationException) | Status 403 with the error type `NotLoggedInException`, not 401 |
| The key is valid and its user lacks the permission | [`AzuraCastPermissionDeniedException`](xref:AzuraCast.Api.Errors.AzuraCastPermissionDeniedException) | Status 403 with the error type `PermissionDeniedException` |

A revoked key is deleted on the server, so expect the first row.
[Handle errors](handle-errors.md) shows how to catch them.

## Check the result

Ask the account of the key who it is:

```csharp
using AzuraCast.Api.Account;

AzuraCastAccountMe me = await client.Account.GetMeAsync(cancellationToken);

Console.WriteLine($"User {me.Id} has {me.Roles.Count} role(s).");
```

The line shows the user of the key.
For a failure see [the authentication exception](troubleshoot-the-client.md#the-call-fails-with-an-authentication-exception) and [the permission exception](troubleshoot-the-client.md#the-call-fails-with-a-permission-exception) of the troubleshooting guide.

## Related

- [Connect to an AzuraCast installation](connect-to-an-installation.md)
- [Handle errors](handle-errors.md)
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Security rules](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/000-handbook/085-api-key-and-logs.md#the-api-key)
- [Options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)
