---
title: Troubleshoot the client
type: guide
summary: Find the symptom of a failing call, a host that does not start, a silent live feed, a missing log record or a model in your own JSON context, learn its causes and apply the fix.
audience: [agent, human]
covers: [src/AzuraCast.NET/Errors/**, src/AzuraCast.NET/AzuraCastClientOptions*.cs, src/AzuraCast.NET/AzuraCastConnection.cs, src/AzuraCast.NET/Http/AzuraCastHttp*.cs, src/AzuraCast.NET/Http/AzuraCastResilienceLogging.cs, src/AzuraCast.NET/PublicApi/NowPlaying/Live/**, src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs, src/AzuraCast.NET/Serialization/**]
last_reviewed: 2026-12-24
status: current
---

# Troubleshoot the client

A client that fails shows one of a few symptoms, and each has a short list of causes.
Use this guide to find the symptom that you see, to tell its causes apart and to apply the fix.

## Before you start

- The message of the exception, or the log line, that you see.
  `Message` names the method and the path, and `StatusCode` and `ErrorType` tell the kind of answer ([Handle errors](handle-errors.md)).
- For a log that holds more than the default, the level `Debug` for `AzuraCast.Api` ([Log the calls](log-the-calls.md)).

## Steps

Each step is a symptom: find the heading that matches what you see, find its cause in the list and apply the fix.

### The call fails with a transport exception

An [`AzuraCastTransportException`](xref:AzuraCast.Api.Errors.AzuraCastTransportException) means that no answer came from the server, or that the answer could not be read to its end.
The cause is one of these:

- The address is wrong: a typo in the host, a wrong port, or `https://` for a server that answers `http://` and the other way round.
  Open the address in a browser on the same machine, and correct `BaseAddress`.
- The server is down, or a firewall blocks it.
  A refused connection of a GET is tried again up to three times, so with the default timeouts the call fails after about 16 seconds (measured on 2026-12-20).
  A POST, PUT, PATCH or DELETE is not tried again, apart from the chunks of a large upload before the last one ([Handle errors](handle-errors.md#know-what-the-library-has-tried)).
  Start the server or open the port.
  To fail sooner, lower `AttemptTimeout` and `TotalRequestTimeout` ([options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)).
- A timeout ran out.
  The message says `the request timed out`, and the log at `Debug` names the timeout (event 2204).
  Raise the timeout that it names, or find why the server is slow.
  A large list, such as a long song history, can take close to the default `AttemptTimeout` before its first header, so read it [page by page](call-the-api.md#read-a-large-list-page-by-page).
- The circuit breaker is open.
  The message says so, and every call to that server, uploads and downloads aside, fails at once for a short time (5 seconds by default) after many failures.
  Wait, and look for the failure that opened it: event 2201 at `Debug` names its cause.

The `InnerException` holds the framework's description, such as `No such host is known` or a certificate error, and it can name the host and the port.
Read it on your machine, and do not write it to a log that leaves it.

### An upload is refused as too large

An upload throws an [`AzuraCastApiException`](xref:AzuraCast.Api.Errors.AzuraCastApiException) with the status 413.
The request was larger than the server or a proxy in front of it accepts, which is 50 MB for a default AzuraCast and 1 MB for a default nginx.
The cause is one of these:

- `UploadChunkSize` is above that limit.
  Lower it, down to 64 KiB, or raise the limit of the proxy ([options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)).
  A request holds a little more than one chunk, so keep the size clearly below the limit.
- The upload is the import of a playlist or of a playlist configuration, which always goes in one request.
  Raise the limit of the proxy.

### The host does not start

An `OptionsValidationException` when the host starts, or an `ArgumentException` or `ArgumentOutOfRangeException` from the delegate of `AddAzuraCast`, means that an option is wrong.
For a value from configuration that a setter or the binder refuses, the message names the instance, the option and its configuration path.
No message holds the key.
The cause is one of these:

- `BaseAddress` is missing.
  The section path of the registration differs from the path in the file, or the file is not read: `appsettings.json` is read from the folder that the program runs in.
- `BaseAddress` is not an absolute `http://` or `https://` address, or it has user information, a query or a fragment.
- The address starts with `http://` and `AllowInsecureHttp` is off.
  Use `https://`, or set the switch for a local test server only ([Connect to an AzuraCast installation](connect-to-an-installation.md#know-what-is-checked-and-when)).
- The address holds an IPv6 zone ID such as `%25eth0`.
  Give the address without it, or a host name.
- A timeout or `UploadChunkSize` is outside its range, or `TotalRequestTimeout` is shorter than `AttemptTimeout`.
  A timeout in a file is text such as `00:00:10`.
- The key holds a space or a character that is not printable ASCII, for example from a copy that picked up a line break.
- Two registrations have the same name, which throws an `InvalidOperationException`.

When the values changed while the host ran, the next call throws an [`AzuraCastConnectionException`](xref:AzuraCast.Api.Errors.AzuraCastConnectionException) whose inner exception is the same options failure.

### The call fails with an authentication exception

An [`AzuraCastAuthenticationException`](xref:AzuraCast.Api.Errors.AzuraCastAuthenticationException) is the answer 403 with the error type `NotLoggedInException`, or a 401, such as from a proxy that asks for its own sign-in.
With the 403, the server saw no valid key.
The cause is one of these:

- The connection has no key, and the call is not a public one.
- The key is wrong or revoked: a revoked key is deleted on the server.
  Create a new one ([Create and store an API key](create-and-store-an-api-key.md)).
- The key is stored but not read.
  User secrets are read in the `Development` environment only, so set `DOTNET_ENVIRONMENT` to `Development`, or in an ASP.NET Core application `ASPNETCORE_ENVIRONMENT`.
- An environment variable has a single underscore where the path needs two (`AzuraCast__Main__ApiKey`), or its path differs from the section of the registration.

`client.Account.GetMeAsync` needs a key, so it shows at once whether the key is found and right.

### The call fails with a permission exception

An [`AzuraCastPermissionDeniedException`](xref:AzuraCast.Api.Errors.AzuraCastPermissionDeniedException) is the answer 403.
With the error type `PermissionDeniedException`, the key is valid, and its user lacks the permission of the method.
The documentation of the method names it, such as `manage station broadcasting` or `administer all`.
Give the user a role with that permission in AzuraCast, or use the key of a user that has it.
A remote relay that AzuraRelay manages gives the same error type for every key, because no key may change it.
With the error type `Error`, AzuraCast refuses the action itself, such as a change or a removal of the user that the key belongs to, or the dashboard charts while analytics are disabled.
With no `ErrorType`, the answer comes from something in front of AzuraCast, such as a proxy or a firewall.

### The call fails with a not found exception

An [`AzuraCastNotFoundException`](xref:AzuraCast.Api.Errors.AzuraCastNotFoundException) is the answer 404.
The cause is one of these:

- The station, or the item in it, does not exist: the message ends with `(NotFoundException): Station not found.` or a similar text.
  Check the ID or the short name, and that the station is the one of the installation that you connected to.
- The station is not public, and the connection has no key, or the user of its key has no permission on the station.
  AzuraCast answers the public calls of such a station with the same text.
- The station exists, but the server has no now-playing data for it yet, or the log that you read has no file yet.
- Every call fails, even for a station that exists: `BaseAddress` misses the path of an installation that runs below one, such as `https://<azuracast host>/azuracast`.
  The message then ends with `(HttpNotFoundException): Not found.`, because the server knows no such path (checked on 2026-12-20).
- `WatchAsync` fails at once with this exception for a station that does not exist, and does not stay silent.

### The call fails with a response format exception

An [`AzuraCastResponseFormatException`](xref:AzuraCast.Api.Errors.AzuraCastResponseFormatException) means that the server answered with success, and the library could not read the body.
The message tells the cases apart:

- The message says `instead of JSON` and `ContentType` and `ResponseExcerpt` show a page.
  A reverse proxy, a login page, a maintenance page or the website of the host answers instead of the API.
  Open the address of the call in a browser, and correct `BaseAddress` or the proxy.
  The log shows the warning 1001.
- The message says `a body that does not fit` and names the operation, or a model for a status answer or the live feed.
  The server sends a shape that the model does not know, usually because it runs another version of AzuraCast than the one the package version names ([the version scheme](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/500-operations/025-releases.md#the-version-scheme)).
  The log shows the warning 1002 with the problem and no value.
  Update the library, or report it.
- The message says `cannot be decompressed or decoded`, and the inner exception tells which.
  The compression of the answer is damaged or its content type names an unknown charset, which a reverse proxy can cause.
  Correct the proxy.
- The message says `without a usable cookie app_session`, and `GetPasskeyRegistrationAsync` threw it.
  The answer lacks the cookie of the session that holds the challenge, for example because a reverse proxy removes the `Set-Cookie` header.
  Correct the proxy.
- The message says `instead of an event stream`, and `WatchAsync` threw it.
  Something else answers the address of the live feed, such as a reverse proxy.
  Correct how the proxy passes `/api/live/` ([Let the reverse proxy pass the feed through](watch-now-playing.md#let-the-reverse-proxy-pass-the-feed-through)).

### The endpoint answers 404 or 400

A `404` of your webhook endpoint means that the secret in the URL of the webhook differs from the secret of the endpoint, or that the endpoint has no secret, because its configuration was not read.
A `400` means that [`AzuraCastWebhookPayload`](xref:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload) threw an `AzuraCastResponseFormatException`.
Either the body is not the now-playing object, and `ResponseExcerpt` shows its start, or it is longer than the limit of `ParseAsync` (1 MiB by default), and `ResponseExcerpt` is `null`.
The cause is a webhook of another type than `generic`, a body that a proxy changed, or a request that did not come from AzuraCast.

### No webhook call arrives

The server calls an endpoint only if it may and if the song can be built.
The cause is one of these ([Receive AzuraCast webhooks](receive-webhooks.md#before-you-start)):

- The setting `filter_local_user_urls` is on, and the URL resolves to a loopback, link-local, private or reserved address.
  Only the log of the server says why the call was refused.
- The server runs AzuraCast 0.24.1 or older, which sends no call for a live song without art while no default album art is uploaded.
  Update AzuraCast, or upload a default album art (the custom asset `album_art`).
- The server cannot reach the URL.

### The live feed stays silent

`WatchAsync` waits and yields no update although the station plays.
The cause is one of these:

- The reverse proxy buffers or compresses the feed, or talks HTTP/1.0 to AzuraCast.
  A feed that is silent over HTTP/1.1 and answers over HTTP/2 points to it.
  Apply the settings of [Let the reverse proxy pass the feed through](watch-now-playing.md#let-the-reverse-proxy-pass-the-feed-through).
- The server runs AzuraCast 0.24.2 or older, whose now-playing worker sizes its pool once at start, from the stations that have started.
  Such a server publishes nothing for up to 10 minutes when its first station starts later.
  Update AzuraCast, or restart the container that runs the worker.
- The feed dropped and reconnects: the log shows the warning 1005.
  The enumeration ends with its exception when the attempts are used up ([Tune the reconnects](watch-now-playing.md#tune-the-reconnects)).

Where the proxy cannot change, poll with `GetAsync` instead ([Poll where the feed is not available](watch-now-playing.md#poll-where-the-feed-is-not-available)).

### No record of the library appears in the log

The records of the categories under `AzuraCast.Api` are missing.
The cause is one of these:

- The level for `AzuraCast.Api` is above what you look for.
  The default log shows only the warnings of the library, and the flow of a call needs `Debug`.
- A more specific entry of the logging configuration sets the level higher.
- Code of your own compares the category with `AzuraCast.Api` exactly, but each class logs under a category that starts with it ([Log the calls](log-the-calls.md#set-the-level-of-the-category)).
- The client comes from the static [`AzuraCastClient`](xref:AzuraCast.Api.AzuraCastClient), which has a service provider of its own and logs nothing.
  Register the client with `AddAzuraCast` ([Connect to an AzuraCast installation](connect-to-an-installation.md)).

### The log of Polly names the host

The records of the category `Polly`, which runs the retries, carry the host and the port in a message and in the exception of a retry.
Set the category to `None`, because its retry records are warnings themselves and `Warning` keeps them, and read the retries from the events 2200 to 2204 of the library, which name no host ([Quieten the resilience records of Polly](log-the-calls.md#quieten-the-resilience-records-of-polly)).

### A model of the library in a JSON context of your own fails to read

A `JsonSerializerContext` of your own that lists a model of the library fails to read the JSON of AzuraCast with a `JsonException` such as `JSON deserialization for type 'AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlaying' was missing required properties including: 'Station'`.
The options decide the names of the properties, and the names of AzuraCast are in snake case, such as `is_online`.
A context without a naming policy reads `IsOnline` instead.
A context, yours or the library's, that you combine into options with another naming policy, such as the options of an ASP.NET Core host, reads the names of that policy, such as `isOnline`.

- Set `PropertyNamingPolicy = JsonKnownNamingPolicy.SnakeCaseLower` and `UseStringEnumConverter = true` in the `[JsonSourceGenerationOptions]` of your context, as in [Serialise the models yourself](publish-with-native-aot.md#serialise-the-models-yourself).
- Or read the model with [`AzuraCastJson.Options`](xref:AzuraCast.Api.Serialization.AzuraCastJson.Options), which carry the naming of the API.

A trial on 2026-12-20, with native AOT on net11.0 and net10.0, showed:

- Options with the default naming failed with this exception, also with the resolver of the library behind them.
- With the naming policy, a context of the app read and wrote the models, the empty list of the links included, and the build showed no warning SYSLIB1220.

## Check the result

Make the call that failed again, or start the host again.
It succeeds when the call returns its result, the host starts, the live feed yields an update within 15 seconds, the endpoint answers `204` or the log shows the record that you looked for.
The program of [Connect to an AzuraCast installation](connect-to-an-installation.md#check-the-result) prints the number of public stations and the ID of the user of the key, which proves the address and the key in one run.
When the symptom stays, raise the log to `Debug` ([Log the calls](log-the-calls.md)) and read the record that names the failing step.

## Related

- [Handle errors](handle-errors.md)
- [Log the calls](log-the-calls.md)
- [Exceptions](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/095-exceptions.md) lists every trigger of every exception.
- [Log events](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/105-log-events.md)
- [Options](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/085-options.md)
