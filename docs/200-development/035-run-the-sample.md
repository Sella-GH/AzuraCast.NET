---
title: Run the sample against your own AzuraCast instance
type: guide
summary: Store the base address and API key of your instance in user secrets or environment variables, run the console sample, and turn on the Trace log of the library.
audience: [agent, human]
covers: [samples/AzuraCast.NET.Samples.Console/**, src/AzuraCast.NET/Logging/AzuraCastTraceFormat.cs, src/AzuraCast.NET/AzuraCastClientFactory.cs, src/AzuraCast.NET/AzuraCastClientOptions*.cs, src/AzuraCast.NET/AzuraCastOptionFailure.cs, scripts/LocalCheckAot.psm1]
last_reviewed: 2026-12-25
status: current
---

# Run the sample against your own AzuraCast instance

The console sample in [samples/AzuraCast.NET.Samples.Console/](../../samples/AzuraCast.NET.Samples.Console/) reads each area of an AzuraCast instance once and then stops itself: the stations that are playing, the account of the key, one station with a streamed download of one media file, and the users of the administration.
Use it to try a change of the library against a real server.
It calls the instance you name, so use an instance and an API key that you own.
Two more samples sit beside it in [samples/](../../samples/): a [webhook receiver](../300-guides/receive-webhooks.md#run-the-sample) and a [live-feed watcher](../300-guides/watch-now-playing.md#run-the-sample), each run from its guide.

## Before you start

- Finish the [setup](005-setup.md); the sample needs the .NET 11 runtime.
- An AzuraCast instance that the machine can reach, and an API key ([create one](../300-guides/create-and-store-an-api-key.md)).
- Never write the key or the host into a file of the repository: [AGENTS.md](../../AGENTS.md) forbids it.

## Steps

### Store the settings in the user secrets

Store the settings in the user secrets of the sample, which has the ID `azuracast-net-samples-console`.
They live in your user profile, outside the repository:

```bash
dotnet user-secrets set "AzuraCast:BaseAddress" "https://<azuracast host>" --project samples/AzuraCast.NET.Samples.Console
dotnet user-secrets set "AzuraCast:ApiKey" "<api key>" --project samples/AzuraCast.NET.Samples.Console
```

As an alternative, set the environment variables `AzuraCast__BaseAddress` and `AzuraCast__ApiKey` in the shell that runs the sample.
When both are set, the user secrets win.
An `http://` base address, such as a local test server, also needs `AzuraCast:AllowInsecureHttp` set to `true`, because it sends the key in clear text.

### Run the sample

Run the sample:

```bash
dotnet run --project samples/AzuraCast.NET.Samples.Console -c Release
```

### Trace logging

> [!WARNING]
> With `LogSensitiveData` on, the output holds your API key and your host name.
> Turn it on only on your own machine, and keep that output out of issues, pull requests and documents.

The library writes the requests, the answers and the choices that it makes as `Debug` and `Trace` records of categories that start with `AzuraCast.Api` ([log events](../400-reference/105-log-events.md)).
The sample reads the `Logging` section of its configuration, so user secrets turn the category up without a change of code:

```bash
dotnet user-secrets set "Logging:LogLevel:AzuraCast.Api" "Trace" --project samples/AzuraCast.NET.Samples.Console
```

As an alternative, set the environment variable `Logging__LogLevel__AzuraCast.Api` to `Trace` (or `Debug`) for the run.
The name has a dot, which `export` of bash rejects, so bash sets it for one command with `env`, and PowerShell uses braces:

```bash
env 'Logging__LogLevel__AzuraCast.Api=Trace' dotnet run --project samples/AzuraCast.NET.Samples.Console -c Release
```

```powershell
${env:Logging__LogLevel__AzuraCast.Api} = 'Trace'
```

With the level at `Trace` and nothing else set, the records of the library mask the key as `***`, leave out the host and show a body as its content type and length.
The resilience records of Polly, such as the `Warning` of a retry, can still name the host, so check the output before you share it ([log the calls](../300-guides/log-the-calls.md#quieten-the-resilience-records-of-polly)).
To see the raw data, set the switch of the instance as well:

```bash
dotnet user-secrets set "AzuraCast:LogSensitiveData" "true" --project samples/AzuraCast.NET.Samples.Console
```

With the switch on the output also holds the bodies of the answers, and the library logs a warning at the start.
Turn both settings off again; `dotnet user-secrets remove` needs the name and the project:

```bash
dotnet user-secrets remove "AzuraCast:LogSensitiveData" --project samples/AzuraCast.NET.Samples.Console
dotnet user-secrets remove "Logging:LogLevel:AzuraCast.Api" --project samples/AzuraCast.NET.Samples.Console
```

### Publish with Native AOT

The sample is published with Native AOT, which shows a consumer that the calls that it makes raise no trimming or AOT warning:

```bash
dotnet publish samples/AzuraCast.NET.Samples.Console -c Release
```

The [AOT check](../500-operations/005-ci.md#the-aot-check) of the local check runs the same publish with `-warnaserror` and also publishes and runs the consumer [tests/AzuraCast.NET.AotCheck/](../../tests/AzuraCast.NET.AotCheck/), whose publish analyses the whole library and not only the members that a program calls.

## Check the result

The sample logs one line per read, one more for each station of the now-playing list, and then the host shuts down; the exit code is 0 when every call that the key may make succeeded.
Read it with `echo $?` in Bash or `$LASTEXITCODE` in PowerShell.
Between the lines of the sample the resilience pipeline of Polly logs two `info` lines per request, which `Logging:LogLevel:Polly` set to `Warning` hides, in the user secrets or as `Logging__LogLevel__Polly`.

- A key without the permission for the station or the administration ([`AzuraCastPermissionDeniedException`](../../src/AzuraCast.NET/Errors/AzuraCastPermissionDeniedException.cs)): the sample logs a warning for that area and goes on.
- A public now-playing list without a station, such as on an installation whose stations have no public page: the sample logs a warning, skips the station and the download, and goes on.
- A key that the instance rejects, or any other failed call ([`AzuraCastException`](../../src/AzuraCast.NET/Errors/AzuraCastException.cs)): for a rejected key the sample logs the status and the AzuraCast error type, and for any other failed call also the method and the request path, never the key or the host, and the exit code is 1.
- A download that breaks off while it is read (an `IOException` of the stream): the sample logs that the download broke off and the exit code is 1.
- Ctrl+C cancels the calls that are running and ends with the exit code 1.
- A missing base address or an invalid setting stops the host at its start, with a message that names the instance and the option, and the exit code is not 0; no call is made.
  The message also names the configuration path when the configuration holds a value that the option refuses on its own, such as a relative address, but not for a missing address or an `http://` address without `AllowInsecureHttp` ([how an invalid value surfaces](../400-reference/085-options.md#how-an-invalid-value-surfaces)).
- A missing API key does not stop the host: the sample calls without a key, and a call that needs one fails.

The download copies the file into `Stream.Null`, so nothing is written to disk.
The sample only reads and never changes anything on the server.

## Related

- [Build, pack and test](025-build-and-test.md)
- [Program.cs](../../samples/AzuraCast.NET.Samples.Console/Program.cs) binds the `AzuraCast` configuration section into the library's [`AzuraCastClientOptions`](../../src/AzuraCast.NET/AzuraCastClientOptions.cs) with `AddAzuraCast`, which checks them at the start of the host.
- [SampleService.cs](../../samples/AzuraCast.NET.Samples.Console/SampleService.cs) makes the calls.
