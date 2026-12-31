---
title: Webhooks
type: guide
summary: Receive the calls of a generic webhook in ASP.NET Core, protect the endpoint with a secret or a password, and create and test the webhook in AzuraCast or in code.
audience: [agent, human]
covers: [src/AzuraCast.NET/Stations/Webhooks/AzuraCastWebhookPayload.cs, src/AzuraCast.NET/Stations/Webhooks/IAzuraCastStationWebhooksApi.cs, src/AzuraCast.NET/Stations/Webhooks/AzuraCastStationWebhook*Generic*.g.cs, samples/AzuraCast.NET.Samples.Webhooks/**]
last_reviewed: 2026-12-30
status: current
---

# Webhooks

With a webhook, AzuraCast calls your web application when something happens on a station.
You write the endpoint, and the library reads the body for you.

## Add the endpoint

This is a complete `Program.cs` for ASP.NET Core.
The URL ends with a secret that only you and AzuraCast know, because anybody could call the endpoint otherwise:

```csharp
using System.Security.Cryptography;
using System.Text;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Stations.Webhooks;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);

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
        app.Logger.LogInformation("{Station} plays {Song}.", payload.Station.Name, payload.NowPlaying?.Song.Text);
        return Results.NoContent();
    }
    catch (AzuraCastResponseFormatException)
    {
        return Results.BadRequest();
    }
});

app.Run();
```

`ParseAsync` reads at most 1 MiB, which you can change with `maxBytes`.
If you hold the body as bytes already, `AzuraCastWebhookPayload.Parse` reads those.
Answer quickly and do longer work afterwards, because AzuraCast waits only for a short time.

> [!WARNING]
> Serve the endpoint over HTTPS only, and keep the secret out of your repository and your logs.
> The request log of ASP.NET Core writes the URL with the secret, so keep the line with `AddFilter`, which turns that log off.

## Use a password instead

The webhook form of AzuraCast also has a user name and a password, which arrive as basic authentication.
Your URL then holds no secret, and you check the header:

```csharp
using System.Security.Cryptography;
using System.Text;

public static class WebhookPassword
{
    public static bool Matches(HttpRequest request, string user, string password)
    {
        string expected = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes($"{user}:{password}"));
        string actual = request.Headers.Authorization.ToString();

        return password.Length > 0 && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(actual), Encoding.UTF8.GetBytes(expected));
    }
}
```

Answer with `Results.Unauthorized()` when it returns `false`.

## Create the webhook

In AzuraCast, open **Web Hooks** in the menu of the station and add one of the type **Generic Web Hook**.
Enter the URL of your endpoint, `https://<your app host>/webhooks/azuracast/<secret>`, and choose the triggers.

You can also create it in code, with a key that has the station permission `manage station web hooks`:

```csharp
using AzuraCast.Api.Stations.Webhooks;

AzuraCastStationWebhookGenericCreateRequest request = new()
{
    Name = "Radio app",
    IsEnabled = true,
    Triggers = [AzuraCastWebhookTrigger.SongChanged],
    Config = new AzuraCastStationWebhookConfigGenericRequest
    {
        WebhookUrl = "https://<your app host>/webhooks/azuracast/<secret>"
    }
};

AzuraCastStationWebhook created = await client.Station(1).Webhooks.CreateAsync(request, cancellationToken);
```

`BasicAuthUsername` and `BasicAuthPassword` of the same `Config` set the password of [Use a password instead](#use-a-password-instead).

While the setting `filter_local_user_urls` is on, AzuraCast refuses a URL on its own machine or in a private network.
An administrator can turn it off, in AzuraCast or with `client.Admin.Settings`.

## Test the webhook

Press the test button of the webhook in AzuraCast, or send the test in code with the ID of the webhook:

```csharp
await client.Station(1).Webhooks.TestAsync(5, cancellationToken);
```

Both send what the station plays now, and your endpoint answers `204`.
For another answer or none at all, see [Troubleshooting](troubleshoot-the-client.md#the-endpoint-rejects-the-webhook).

## Find out what happened

The call does not say which trigger caused it.
Compare the values with those of the last call:

| What happened | Where you see it |
|---|---|
| A new song | `NowPlaying.ShId` is another one |
| A live DJ started or stopped | `Live.IsLive`, with the name in `Live.StreamerName` |
| A listener came or left | `Listeners.Current` |
| The station went on or off air | `IsOnline` |

Another way is one webhook for each trigger, each with a URL of its own.

## Run the sample

The [sample project](https://github.com/Sella-GH/AzuraCast.NET/tree/main/samples/AzuraCast.NET.Samples.Webhooks) is a finished receiver with a secret in the URL.
Clone the repository, choose a secret and start it:

```bash
dotnet user-secrets set "Webhook:Secret" "<secret>" --project samples/AzuraCast.NET.Samples.Webhooks
dotnet run --project samples/AzuraCast.NET.Samples.Webhooks -c Release
```

The environment variable `Webhook__Secret` works as well.
You can try it without AzuraCast, with a recorded call and the port that the sample prints:

```powershell
$body = (Get-Content tests/AzuraCast.NET.Tests/Fixtures/Webhooks/test-button.json -Raw | ConvertFrom-Json).body
(Invoke-WebRequest -Method Post -ContentType 'application/json' -Body $body "http://localhost:<port>/webhooks/azuracast/<secret>").StatusCode
```
