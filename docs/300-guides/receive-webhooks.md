---
title: Receive AzuraCast webhooks
type: guide
summary: Add a generic webhook to a station, receive its calls in an ASP.NET Core endpoint, read the body with AzuraCastWebhookPayload and protect the endpoint.
audience: [agent, human]
covers: [src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs, samples/AzuraCast.NET.Samples.Webhooks/**, tests/AzuraCast.NET.Tests/Fixtures/Webhooks/**]
last_reviewed: 2026-12-24
status: current
---

# Receive AzuraCast webhooks

AzuraCast calls a URL of yours when something happens on a station, so your application learns of a song change or a listener without polling.
Use this guide to receive those calls and turn each body into an [`AzuraCastNowPlaying`](xref:AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlaying), without JSON code of your own.
The library hosts no endpoint: it only reads the body.

## Before you start

- A station with a webhook of the type `generic`; add it in the web interface of AzuraCast under the station's web hooks, and pick the triggers you need (`song_changed`, `song_changed_live`, `listener_gained`, `listener_lost`, `live_connect`, `live_disconnect`, `station_offline`, `station_online`).
- A URL of your endpoint that the AzuraCast server can reach.
  While the administrator setting `filter_local_user_urls` is on, the server refuses a webhook URL that resolves to a loopback, link-local, private or reserved address, and only the log of the server says why.
  Turn the setting off in the system settings of AzuraCast to call an endpoint on the same machine or network.

## What AzuraCast sends

- Every call is a `POST` with `Content-Type: application/json` and `User-Agent: GuzzleHttp/7`.
- The body is the bare now-playing object of the station: `station`, `listeners`, `live`, `now_playing`, `playing_next`, `song_history`, `is_online` and `cache`.
  [`AzuraCastWebhookPayload`](xref:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload) reads it into an `AzuraCastNowPlaying`.
- No header and no field names the trigger, and the call carries no signature.
  Tell what happened from the values: `IsOnline` for a station that went offline or online, `Live.IsLive` and `Live.StreamerName` for a live session, `Listeners.Current` for a listener change, and a new `NowPlaying.ShId` for a song change.
  The test button of the webhook form sends the current now-playing object.
- During a live session the now-playing song carries the title of the DJ, `Streamer` holds the display name of the DJ, `Duration` is `0`, and `PlaylistSource` is `null`.
  A DJ stream without titles keeps the last song of the AutoDJ.
- Redirects are off and the call times out after the timeout of the webhook, so answer quickly and do the work afterwards.

## Steps

### Add an endpoint

Add an endpoint that reads the body with `ParseAsync`.
The code protects itself with a secret in the URL and answers `400` for a body that is no payload.
In `Program.cs` of an ASP.NET Core project:

```csharp
using System.Security.Cryptography;
using System.Text;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Stations.Webhooks;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
WebApplication app = builder.Build();

byte[] expected = Encoding.UTF8.GetBytes(app.Configuration["Webhook:Secret"] ?? string.Empty);

app.MapPost("/webhooks/azuracast/{secret}", async (string secret, HttpRequest request, CancellationToken cancellationToken) =>
{
    if (expected.Length is 0 || !CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(secret), expected))
    {
        return Results.NotFound();
    }

    try
    {
        AzuraCastNowPlaying payload = await AzuraCastWebhookPayload.ParseAsync(request.Body, cancellationToken: cancellationToken);
        app.Logger.LogInformation("{Station} is online: {IsOnline}, live: {IsLive}.", payload.Station.Shortcode, payload.IsOnline, payload.Live.IsLive);
        return Results.NoContent();
    }
    catch (AzuraCastResponseFormatException)
    {
        return Results.BadRequest();
    }
});

app.Run();
```

`Parse` does the same for a body that you already hold as `ReadOnlySpan<byte>`.
A body that is empty, is no JSON, has another shape or repeats a property that the library reads throws an [`AzuraCastResponseFormatException`](xref:AzuraCast.Api.Errors.AzuraCastResponseFormatException) with a short `ResponseExcerpt`, which is `null` for an empty or blank body.
The excerpt is only shortened and can name a host, because the library does not know the host of the sender.
The library never lets a `JsonException` out.

### Protect the endpoint

Anyone who finds the URL can call the endpoint, so protect it:

- Serve it over HTTPS only, so the secret or the password does not cross the network in the clear.
- Put a long random secret of letters and digits in the path, as above (a `/` in it never matches the route), or set the basic authentication of the webhook (user name and password in its form) and check the `Authorization` header in the endpoint.
- Keep the secret in the configuration of your application (user secrets, environment variables or a vault), never in a file of a repository, and do not log the URL.
- Treat the body as untrusted input: AzuraCast signs nothing, so read only what you need and limit the size of the request in your server.
  `ParseAsync` reads at most `maxBytes`, or 1 MiB (`AzuraCastWebhookPayload.DefaultMaxBytes`) where it is `null`, its default, and throws an `AzuraCastResponseFormatException` for a longer body without reading further.
  The sample sets the limit of Kestrel to the same 1 MiB and filters the request log of the framework, which would write the URL with the secret.

### Run the sample

The project [AzuraCast.NET.Samples.Webhooks](https://github.com/Sella-GH/AzuraCast.NET/tree/main/samples/AzuraCast.NET.Samples.Webhooks) holds the endpoint above, with a limit for the body and without the URL in its log.
Its handler takes the `HttpContext` and sets the status code itself, because a handler that binds parameters such as `string secret` needs reflection or the request delegate generator, and the sample is built with the trim and AOT analysers on.
It needs no AzuraCast address or API key, only the secret of the URL.
Store the secret in its user secrets, which live in your user profile, outside the repository, and start the receiver:

```bash
dotnet user-secrets set "Webhook:Secret" "<secret>" --project samples/AzuraCast.NET.Samples.Webhooks
dotnet run --project samples/AzuraCast.NET.Samples.Webhooks -c Release
```

As an alternative, set the environment variable `Webhook__Secret`.
Without a secret the receiver logs an error and ends with the exit code 1.
It listens on the URL that its start log names; set `ASPNETCORE_URLS` to choose another.

To try it without AzuraCast, post a recorded body to the local receiver with the port from the start log.
A fixture file holds the recorded call, so its `body` property is the body to send:

```powershell
$body = (Get-Content tests/AzuraCast.NET.Tests/Fixtures/Webhooks/test-button.json -Raw | ConvertFrom-Json).body
(Invoke-WebRequest -Method Post -ContentType 'application/json' -Body $body -SkipHttpErrorCheck "http://localhost:<port>/webhooks/azuracast/<secret>").StatusCode
```

The answer is `204` and the receiver logs the station; another secret in the path gets `404`, a body that is no now-playing object gets `400`, and a body over 1 MiB gets `413`.

### Enter the URL in the webhook

In the form of the generic webhook, enter the URL of the endpoint (`https://<your app host>/webhooks/azuracast/<secret>`) and press the test button.

## Check the result

Press the test button, or change the song of the station.
The endpoint answers `204`, and the log line shows the shortcode of the station.
For a `404`, a `400` or an exception see [Troubleshoot the client](troubleshoot-the-client.md#the-endpoint-answers-404-or-400).

The library tests cover the parser with the bodies of every trigger and of the test button, recorded on AzuraCast 0.24.4 and anonymised ([how the payloads are captured](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/200-development/085-record-webhook-payloads.md)):

```bash
dotnet test --project tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj -c Release --filter "FullyQualifiedName~Webhook"
```

## Related

- [Record test fixtures from a local AzuraCast](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/200-development/055-record-fixtures.md)
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Exceptions](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/400-reference/095-exceptions.md)
- [Serialisation](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/100-architecture/055-serialisation.md)
