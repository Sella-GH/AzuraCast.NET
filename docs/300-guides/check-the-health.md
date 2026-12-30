---
title: Check the health of an installation
type: guide
summary: Report from an ASP.NET Core health endpoint whether an AzuraCast installation answers, with a timeout of its own, for one of several instances, and know what the check does not prove.
audience: [agent, human]
covers: [src/AzuraCast.NET/PublicApi/IAzuraCastPublicApi.cs, src/AzuraCast.NET/PublicApi/AzuraCastSystemStatus.g.cs, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs, src/AzuraCast.NET/IAzuraCastClientFactory.cs, src/AzuraCast.NET/AzuraCastInstanceRegistry.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs]
last_reviewed: 2026-12-24
status: current
---

# Check the health of an installation

A health check of your application can report whether the AzuraCast installation it depends on answers.
Use this guide to add one: a short class that you copy and own, because the library has no health check and no dependency for one.

## Before you start

- An ASP.NET Core project with a registered installation ([Connect to an AzuraCast installation](connect-to-an-installation.md)).
  ASP.NET Core brings the health checks, so you add no package.
- No API key: the check makes a public call.

## Steps

### Add the health check

The check calls `GetStatusAsync` of [`IAzuraCastPublicApi`](xref:AzuraCast.Api.PublicApi.IAzuraCastPublicApi) and turns every failure into a result.
In `AzuraCastHealthCheck.cs`:

```csharp
using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi;

using Microsoft.Extensions.Diagnostics.HealthChecks;

public sealed class AzuraCastHealthCheck(IAzuraCastClient client) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            AzuraCastSystemStatus status = await client.PublicApi.GetStatusAsync(cancellationToken);
            if (status.Online)
                return HealthCheckResult.Healthy("The installation is online.");

            return new HealthCheckResult(context.Registration.FailureStatus, "The installation reports that it is offline.");
        }
        catch (AzuraCastException exception)
        {
            return new HealthCheckResult(context.Registration.FailureStatus, $"The status call failed with {exception.GetType().Name}.");
        }
    }
}
```

- `FailureStatus` is the status that the registration chooses for a failure, `Unhealthy` by default.
- The description names the type of the exception and nothing else.
  The message can repeat text that the server sent, and the inner exception can name the host and the port ([Handle errors](handle-errors.md#keep-the-host-out-of-your-log)), so neither goes into the result.
- Keep the `catch`: the framework writes the message of an exception that leaves the check into the description and adds the exception to the report.
- The check does not catch an `OperationCanceledException`, because the framework turns its own timeout into a failure.

### Register the check and map an endpoint

Register the check with a name, a tag and a timeout, and map an endpoint that runs the checks with the tag.
In `Program.cs`:

```csharp
using AzuraCast.Api;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"));
builder.Services.AddHealthChecks()
    .AddCheck<AzuraCastHealthCheck>("azuracast", failureStatus: null, tags: ["azuracast"], timeout: TimeSpan.FromSeconds(5));

WebApplication app = builder.Build();

HealthCheckOptions options = new() { Predicate = static registration => registration.Tags.Contains("azuracast") };
app.MapHealthChecks("/health/azuracast", options);

app.Run();
```

- **Set the timeout.**
  The library repeats a failed GET for up to 30 seconds by default ([what the library has tried](handle-errors.md#know-what-the-library-has-tried)), which is longer than most probes wait.
  The timeout of the registration cancels the call with its retries, and the check fails with the description `A timeout occurred while running check.`
  Choose it shorter than the timeout of whatever calls the endpoint.
- **Keep the check out of a liveness probe.**
  A restart of your application does not bring AzuraCast back, so an endpoint that decides about a restart must not run this check.
- **Know what the endpoint shows.**
  The default response is one word, `Healthy` with the status 200, `Degraded` with 200 or `Unhealthy` with 503, and neither the name of the check nor its description.
  A `ResponseWriter` of your own can show both, so leave the `Exception` of an entry out of a public answer.
- **Quieten the retries where a log leaves your machine.**
  While the installation is down, the category `Polly` writes each failed connection with its host and port ([Log the calls](log-the-calls.md#quieten-the-resilience-records-of-polly)).
- **Limit who can call the endpoint.**
  Each request makes a call to the installation, so restrict a public endpoint, such as with `RequireHost` or `RequireAuthorization`.

### Check one of several instances

With a second instance there is no unkeyed [`IAzuraCastClient`](xref:AzuraCast.Api.IAzuraCastClient), so give each check its client by name from the [`IAzuraCastClientFactory`](xref:AzuraCast.Api.IAzuraCastClientFactory).
In `Program.cs`, after an `AddAzuraCast` for each instance and instead of the `AddCheck` above:

```csharp
using AzuraCast.Api;

using Microsoft.Extensions.Diagnostics.HealthChecks;

HealthCheckRegistration main = new
(
    "azuracast-main",
    static services => new AzuraCastHealthCheck(services.GetRequiredService<IAzuraCastClientFactory>().Create("main")),
    failureStatus: HealthStatus.Unhealthy,
    tags: ["azuracast"],
    timeout: TimeSpan.FromSeconds(5)
);

HealthCheckRegistration backup = new
(
    "azuracast-backup",
    static services => new AzuraCastHealthCheck(services.GetRequiredService<IAzuraCastClientFactory>().Create("backup")),
    failureStatus: HealthStatus.Degraded,
    tags: ["azuracast"],
    timeout: TimeSpan.FromSeconds(5)
);

builder.Services.AddHealthChecks().Add(main).Add(backup);
```

The endpoint answers with the worst status of its checks, so here a lost backup gives `Degraded` and a lost main installation gives `Unhealthy`.

### Know what the check does not prove

`Healthy` says that the web server of the installation answered and that its API ran, and nothing more:

- **Not that the API key works.**
  The call sends no key, also when the installation has one.
  Call `client.Account.GetMeAsync` to test the key.
- **Not that a station is on air.**
  The answer looks at no station.
  Read `IsOnline` of `client.PublicApi.NowPlaying.GetAsync` for the station that matters to you.
- **Not that AzuraCast finds itself healthy.**
  AzuraCast 0.24.4 always answers with `online` set to `true`, so a failure shows as a missing answer or an error, and the check reads the property only in case a later version reports more.

## Check the result

Start your application and call the endpoint:

```bash
curl -i https://<your app host>/health/azuracast
```

The answer has the status 200 and the body `Healthy`.
Then set `BaseAddress` to an address where nothing listens, such as a closed port of your machine, and call it again.
The answer has the status 503 and the body `Unhealthy`, at the latest when the timeout of the check runs out.

## Related

- [Handle errors](handle-errors.md)
- [Log the calls](log-the-calls.md)
- [Troubleshoot the client](troubleshoot-the-client.md)
- [Health checks in ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks) describes the response writer, the filters and the publisher for an application without an endpoint.
