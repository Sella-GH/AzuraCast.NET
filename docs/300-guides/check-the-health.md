---
title: Health checks
type: guide
summary: Report from an ASP.NET Core health endpoint whether AzuraCast answers, for one or several installations, and check the API key or a station as well.
audience: [agent, human]
covers: [src/AzuraCast.NET/PublicApi/IAzuraCastPublicApi.cs, src/AzuraCast.NET/PublicApi/AzuraCastSystemStatus.g.cs, src/AzuraCast.NET/IAzuraCastClientFactory.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs]
last_reviewed: 2026-12-30
status: current
---

# Health checks

ASP.NET Core can report the health of your application at an endpoint, and AzuraCast can be a part of it.
The library has no health check of its own, so copy this short class and change it as you like:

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
            return status.Online
                ? HealthCheckResult.Healthy("AzuraCast is online.")
                : new HealthCheckResult(context.Registration.FailureStatus, "AzuraCast is offline.");
        }
        catch (AzuraCastException exception)
        {
            return new HealthCheckResult(context.Registration.FailureStatus, $"The call failed with {exception.GetType().Name}.");
        }
    }
}
```

The result names only the type of the exception, because the exception itself can hold the host of your installation.

## Register the check

Add the check with a timeout, and map an endpoint for it:

```csharp
using AzuraCast.Api;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddAzuraCast("main", builder.Configuration.GetSection("AzuraCast:Main"));
builder.Services.AddHealthChecks()
    .AddCheck<AzuraCastHealthCheck>("azuracast", failureStatus: null, tags: ["azuracast"], timeout: TimeSpan.FromSeconds(5));

WebApplication app = builder.Build();
app.MapHealthChecks("/health/azuracast");
app.Run();
```

The endpoint answers `Healthy` with the status 200, or `Unhealthy` with 503.
Keep the timeout, because the library repeats a failed read for up to 30 seconds, which is longer than most probes wait.

Do not use this endpoint as a liveness probe.
A restart of your application does not bring AzuraCast back.

> [!WARNING]
> Every request to the endpoint calls your AzuraCast server.
> Restrict a public endpoint, for example with `RequireHost` or `RequireAuthorization`.

## Check several installations

Give each check its own client from the factory:

```csharp
using AzuraCast.Api;

using Microsoft.Extensions.Diagnostics.HealthChecks;

HealthCheckRegistration main = new(
    "azuracast-main",
    static services => new AzuraCastHealthCheck(services.GetRequiredService<IAzuraCastClientFactory>().Create("main")),
    failureStatus: HealthStatus.Unhealthy,
    tags: ["azuracast"],
    timeout: TimeSpan.FromSeconds(5));

HealthCheckRegistration backup = new(
    "azuracast-backup",
    static services => new AzuraCastHealthCheck(services.GetRequiredService<IAzuraCastClientFactory>().Create("backup")),
    failureStatus: HealthStatus.Degraded,
    tags: ["azuracast"],
    timeout: TimeSpan.FromSeconds(5));

builder.Services.AddHealthChecks().Add(main).Add(backup);
```

The endpoint reports the worst result, so here a lost backup only gives `Degraded`.

## Check more than the server

The check that you [registered](#register-the-check) proves that AzuraCast answers, and nothing else.
Replace the call to check what matters to you:

| Question | Call |
|---|---|
| Does AzuraCast answer? | `client.PublicApi.GetStatusAsync` |
| Does the API key work? | `client.Account.GetMeAsync` |
| Is a station on air? | `client.PublicApi.NowPlaying.GetAsync`, and then its `IsOnline` |

## Run only this check

When your application has other health checks, choose this one by its tag.
Replace the line with `MapHealthChecks` from [Register the check](#register-the-check):

```csharp
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

app.MapHealthChecks("/health/azuracast", new HealthCheckOptions { Predicate = static check => check.Tags.Contains("azuracast") });
```

Microsoft describes everything else in [Health checks in ASP.NET Core](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks).
