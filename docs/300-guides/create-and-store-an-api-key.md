---
title: API keys
type: guide
summary: Create an API key in AzuraCast or in code, store it in user secrets, an environment variable or a source of your own, and check that it works.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCastConnection.cs, src/AzuraCast.NET/Account/IAzuraCastAccountApi.cs, src/AzuraCast.NET/Admin/IAzuraCastAdminApi.cs, src/AzuraCast.NET/Admin/AzuraCastAdminApiKeyCreateRequest.g.cs, src/AzuraCast.NET/Http/AzuraCastApiKeyHandler.cs, src/AzuraCast.NET/Errors/AzuraCastErrorMapper.cs]
last_reviewed: 2026-12-30
status: current
---

# API keys

An API key lets your application act in AzuraCast as one user, with all permissions of that user.
The calls of `client.PublicApi` need no key, and all others do.

## Create a key in AzuraCast

1. Create a user for your application, with only the roles that it needs.
2. Sign in as that user and open **My Account**.
3. Choose **Add API Key** in the section **API Keys**, and enter a comment that names your application.

> [!WARNING]
> AzuraCast shows a new key only once.
> Copy it before you close the dialogue, or you have to create another one.

## Create a key in code

With a key that works already, your application can create more keys for the same user:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Account;

AzuraCastAccountApiKeyCreateRequest request = new() { Comment = "Radio app" };
AzuraCastAccountNewApiKey created = await client.Account.CreateApiKeyAsync(request, cancellationToken);
```

The key of an administrator can create one for any user, by ID or by e-mail address:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Admin;

AzuraCastAdminApiKeyCreateRequest request = new() { User = new AzuraCastInt64OrString(5), Comment = "Radio app" };
AzuraCastAccountNewApiKey created = await client.Admin.CreateApiKeyAsync(request, cancellationToken);
```

> [!WARNING]
> `created.Key` holds the whole key, and so does the JSON of this object.
> Store it at once and never log it.

`client.Account.ListApiKeysAsync` lists the keys of the user, and `DeleteApiKeyAsync` revokes one.

## Store the key

Keep the key out of your repository.
The names in these commands fit an installation that you registered with the section `AzuraCast:Main`.

**User secrets** are made for development, and your host reads them in the `Development` environment only:

```bash
dotnet user-secrets init --project <project>
dotnet user-secrets set "AzuraCast:Main:ApiKey" "<api key>" --project <project>
```

**An environment variable** works everywhere, and wins over the user secrets.
Two underscores stand for each colon:

# [Bash](#tab/bash)

```bash
export AzuraCast__Main__ApiKey='<api key>'
```

# [PowerShell](#tab/powershell)

```powershell
$env:AzuraCast__Main__ApiKey = '<api key>'
```

---

**A secret store** of your platform, such as a key vault, fits production.
Its configuration provider only has to supply the same name, `AzuraCast:Main:ApiKey`.

**Your own code** can set the key as well, for example from a file that your container mounts:

```csharp
using AzuraCast.Api;

string key = (await File.ReadAllTextAsync("/run/secrets/azuracast")).Trim();

builder.Services.AddAzuraCast("main", options =>
{
    options.BaseAddress = new Uri("https://<azuracast host>/");
    options.ApiKey = key;
});
```

If you make your clients [at run time](connect-at-run-time.md), pass the key to `AzuraCastConnection`.

## Check the key

Ask AzuraCast which user the key belongs to:

```csharp
using AzuraCast.Api.Account;

AzuraCastAccountMe me = await client.Account.GetMeAsync(cancellationToken);
Console.WriteLine($"User {me.Id} has {me.Roles.Count} role(s).");
```

A missing or wrong key gives an [`AzuraCastAuthenticationException`](xref:AzuraCast.Api.Errors.AzuraCastAuthenticationException).
A right key whose user lacks a permission gives an [`AzuraCastPermissionDeniedException`](xref:AzuraCast.Api.Errors.AzuraCastPermissionDeniedException), and the [API reference](xref:apidoc) names the permission of every method.
