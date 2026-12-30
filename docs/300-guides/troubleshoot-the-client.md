---
title: Troubleshooting
type: guide
summary: Find the message or the symptom that you see, with its usual causes and the fix for each.
audience: [agent, human]
covers: [src/AzuraCast.NET/Errors/**, src/AzuraCast.NET/AzuraCastClientOptions*.cs, src/AzuraCast.NET/AzuraCastConnection.cs, src/AzuraCast.NET/Http/AzuraCastHttp*.cs, src/AzuraCast.NET/Http/AzuraCastResilienceLogging.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/**, src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs, src/AzuraCast.NET/Serialization/**]
last_reviewed: 2026-12-30
status: current
---

# Troubleshooting

Look for the exception or the symptom that you see.
If the message of the exception is not enough, set the [log level](log-the-calls.md) of `AzuraCast.Api` to `Debug` and make the call again.

## The host does not start

You see an `OptionsValidationException` or an `ArgumentException`, and its message names the option that is wrong:

- **`BaseAddress` is missing.**
  The section in `AddAzuraCast` has another name than the one in your file, or the file is not in the folder that the program runs in.
- **`BaseAddress` is refused.**
  It must be a full address such as `https://<azuracast host>/`, without a user name, a query or a fragment.
  An `http://` address also needs `AllowInsecureHttp`, which is for local tests only.
- **A timeout is refused.**
  Write it as `00:00:10`, and keep `TotalRequestTimeout` at least as long as `AttemptTimeout`.
- **The API key is refused.**
  It holds a space or a line break, often from copying.

An `InvalidOperationException` means that two installations have the same name.

## The server does not answer

You see an [`AzuraCastTransportException`](xref:AzuraCast.Api.Errors.AzuraCastTransportException):

- **The address is wrong, or the server is down.**
  Open `BaseAddress` in a browser on the same machine.
  Check the port, the firewall and whether the server uses `https://`.
- **The message says `the request timed out`.**
  The log at `Debug` names the timeout, which you can raise in the [options](xref:AzuraCast.Api.AzuraCastClientOptions).
  Read a long list [page by page](lists-and-filters.md#read-page-by-page).
- **The message names the circuit breaker.**
  After many failures the library stops calling the server for 5 seconds.
  Wait, and look in the log for the failure before it.

The `InnerException` holds the reason from .NET, such as a certificate error.
It can name your host, so do not share it.

## The API key is not accepted

You see an [`AzuraCastAuthenticationException`](xref:AzuraCast.Api.Errors.AzuraCastAuthenticationException):

- **The key is wrong or was deleted.**
  Create a [new one](create-and-store-an-api-key.md).
- **The key is not read.**
  User secrets work in the `Development` environment only, so set `DOTNET_ENVIRONMENT` or `ASPNETCORE_ENVIRONMENT` to `Development`.
- **The environment variable has the wrong name.**
  Each colon is two underscores, as in `AzuraCast__Main__ApiKey`.

`client.Account.GetMeAsync` tells you at once whether the key works.

## A permission is missing

You see an [`AzuraCastPermissionDeniedException`](xref:AzuraCast.Api.Errors.AzuraCastPermissionDeniedException), and its `ErrorType` tells you more:

- **`PermissionDeniedException`:** the user of the key lacks a permission.
  The [API reference](xref:apidoc) names it for every method, and you add it to a role of the user in AzuraCast.
- **`Error`:** AzuraCast does not allow the action itself, such as deleting your own user.
- **No `ErrorType`:** a proxy or a firewall in front of AzuraCast refused the request.

## Something is not found

You see an [`AzuraCastNotFoundException`](xref:AzuraCast.Api.Errors.AzuraCastNotFoundException):

- **The station or the item does not exist.**
  Check the ID or the short name, and that you talk to the right installation.
- **The station is not public.**
  A public call then needs the key of a user with a permission on this station.
- **Every call fails like this.**
  AzuraCast runs below a path, and `BaseAddress` lacks it, such as `https://<azuracast host>/azuracast`.

## The answer cannot be read

You see an [`AzuraCastResponseFormatException`](xref:AzuraCast.Api.Errors.AzuraCastResponseFormatException):

- **`instead of JSON`:** a login page, a maintenance page or another website answers.
  `ResponseExcerpt` shows its start.
  Correct `BaseAddress` or the proxy.
- **`a body that does not fit`:** the server runs another version of AzuraCast than the library knows.
  Use the package whose [version](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/500-operations/025-releases.md#the-version-scheme) fits your server.
- **`cannot be decompressed or decoded`:** a proxy damages the answer.
- **`without a usable cookie app_session`:** a proxy removes the `Set-Cookie` header, which a [passkey](passkeys.md) needs.
- **`instead of an event stream`:** a proxy does not pass on `/api/live/`, which the [live feed](watch-now-playing.md#set-up-a-reverse-proxy) needs.

## An upload is too large

You see an [`AzuraCastApiException`](xref:AzuraCast.Api.Errors.AzuraCastApiException) with the status 413, because the server or a proxy accepts only smaller requests.
An nginx without its own setting accepts 1 MB.
Lower `UploadChunkSize` below the limit, or raise the limit of the proxy.
The import of a playlist always goes in one request, so there only the limit helps.

## The live feed stays silent

`WatchAsync` waits, although the station plays:

- **A proxy holds the feed back.**
  Give it the [settings for the feed](watch-now-playing.md#set-up-a-reverse-proxy), or [poll](watch-now-playing.md#poll-at-an-interval) if you cannot change it.
- **The connection drops again and again.**
  The log then shows the warning 1005 with the type of the failure.
- **The server publishes nothing.**
  Restart AzuraCast, and update it if it is not the latest version.

## No webhook call arrives

- **AzuraCast refuses your URL.**
  This happens for a local or private address while the setting `filter_local_user_urls` is on, and only the log of AzuraCast says so.
- **AzuraCast cannot reach your URL.**
  Open it from the server, for example with `curl`.
- **The webhook is off, or lacks the trigger.**
  Check both in AzuraCast, and press the test button.

## The endpoint rejects the webhook

- **`404`:** the secret in the URL differs from the one in your configuration, or your configuration has none.
- **`400`:** the body is not what a webhook of the type `generic` sends, or it is longer than the limit of `ParseAsync`.
  Check the type of the webhook, and look at the `ResponseExcerpt` of the exception.

## No log records

- **The level is too high.**
  Without a setting you see only warnings, and the single calls need `Debug`.
- **Another setting wins.**
  A longer category name, such as `AzuraCast.Api.Http`, overrides `AzuraCast.Api`.
- **Your own filter compares the whole name.**
  Check whether the category starts with `AzuraCast.Api.` instead.
- **The client comes from the static `AzuraCastClient`.**
  That one writes no logs, so [register the client](connect-to-an-installation.md#register-the-client) in your host.

## Polly logs the host

The category `Polly` writes the retries, with the host and the port of your server.
[Turn it off](log-the-calls.md#hide-the-host), and you still see the retries in the records of the library.

## Your JSON context fails

You see a `JsonException` that says `was missing required properties`, for a model of the library in a `JsonSerializerContext` of your own.
Your context expects `IsOnline`, and AzuraCast sends `is_online`.
Set the naming policy as in [Serialise the models yourself](publish-with-native-aot.md#serialise-the-models-yourself), or use `AzuraCastJson.Options`.
