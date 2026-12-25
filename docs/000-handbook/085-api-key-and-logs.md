---
title: The API key and the logs
type: rules
summary: How the library sends the API key, which addresses it connects to, what its log records, spans and exceptions may hold, the one exception for Trace records, and the anonymised fixtures.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCastConnection.cs, src/AzuraCast.NET/Http/AzuraCastApiKeyHandler.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs, src/AzuraCast.NET/Telemetry/**, src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs, src/AzuraCast.NET/Logging/AzuraCastLog.cs, tests/AzuraCast.NET.Tests/FixtureLeakTests.cs, tests/AzuraCast.NET.Tests/FixtureLeakScanner.cs, tests/AzuraCast.NET.Recorder/FixtureSanitiser.cs, samples/AzuraCast.NET.Samples.Console/Program.cs, samples/AzuraCast.NET.Samples.Webhooks/Program.cs, .gitignore]
last_reviewed: 2026-12-25
status: current
---

# The API key and the logs

These rules complete the [security rules](080-security.md).
The library sends an API key to an AzuraCast server and reads what the server answers, so both directions need care.

## Placeholders and test data

1. **Write `<azuracast host>` and `<api key>` in documents and examples,** and `<your app host>` for another host, so the same thing has one name everywhere.
2. **A public host name that a test feeds to the anonymiser or to the rules for example hosts is allowed,** and the host of a recording server never is.
   This is an exception to the rule that no [real host name goes into a test](080-security.md#secrets-and-identifiers), because a public service names nobody's installation and such a test needs a real name.
3. **A sample reads its host, its API key and its webhook secret as [the samples](075-library-layout.md#samples) read every setting.**
   [Program.cs](../../samples/AzuraCast.NET.Samples.Console/Program.cs) of the console sample binds the section `AzuraCast` ([guide](../200-development/035-run-the-sample.md)).
   The webhook sample reads `Webhook:Secret` ([receive webhooks](../300-guides/receive-webhooks.md#run-the-sample)).
4. **Local settings stay out of Git:** the [.gitignore](../../.gitignore) lists `appsettings.Development.json` and `.claude/settings.local.json` ([secrets and identifiers](080-security.md#secrets-and-identifiers)).
5. **The recorder replaces host names, station names, listener addresses and keys with fixed placeholders before it writes a fixture,** because [test data is anonymised](080-security.md#secrets-and-identifiers) ([what the recorder replaces](../200-development/055-record-fixtures.md#what-the-recorder-replaces)).
   It refuses to write a fixture that still holds the key, the base host or any collected origin.
   [`FixtureLeakTests`](../../tests/AzuraCast.NET.Tests/FixtureLeakTests.cs) fails when a committed fixture holds a key, a real address, a real e-mail domain or the host of an address that is neither a [placeholder](../200-development/055-record-fixtures.md#check-the-result) nor one of the public hosts that the test allows.
   It cannot find a real name of a station or a person, unlike the [general rule](080-security.md#secrets-and-identifiers) asks, because a name has no form that a test could know, so a reviewer looks for names in a new recording.

## The API key

1. **The key travels only in the request header `X-API-Key`,** set in [AzuraCastApiKeyHandler.cs](../../src/AzuraCast.NET/Http/AzuraCastApiKeyHandler.cs), never in a body and, as [a secret never goes into an address](080-security.md#logs-and-messages), never in an address.
2. **Never log the key, a header or a request body at `Debug` and above,** and keep them out of exception messages, because messages reach logs and issue reports.
3. **The `Trace` records are the one exception to the ban on secrets in a log.**
   While [LogSensitiveData](../400-reference/085-options.md#the-switch-for-sensitive-data) is on, a `Trace` record of the category `AzuraCast.Api` carries the key, the host and the session cookie of a passkey registration on purpose, for development.
   While it is off the record masks them ([what is masked and when the library warns](../400-reference/105-log-events.md#the-switch-for-sensitive-data)).
   Such a log never goes into a document, an issue or a pull request.
4. **[AzuraCastRequestBuilder.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs) does for every path segment, query key and query value what the rule for [outside input](080-security.md#outside-input) asks.**
   A client never builds an address on its own, because it would go around these checks.

## Connections

1. **Plain `http` to any host needs `allowInsecureHttp`,** so that the caller sets it on purpose, because the key then travels in clear text ([AzuraCastConnection.cs](../../src/AzuraCast.NET/AzuraCastConnection.cs)).
   Any host is allowed, because an AzuraCast often runs in the own network without a certificate.
   This replaces the rule for [connections](080-security.md#connections-and-encryption) that allows plain `http` only for the machine itself or a container network.
2. **The library connects to whatever address the application puts into a connection,** private, loopback and link-local ones included, because the application chooses it and an AzuraCast often runs in the own network.
   This is the exception that the rule for [outside input](080-security.md#outside-input) leaves to a project page.
   A redirect does not widen it, because only a download follows one, and only to the origin of the connection ([redirects for downloads](../100-architecture/025-request-pipeline.md#redirects-for-downloads)).

## Log records and exceptions

1. **An event at `Debug` and above takes only what names a call and its outcome,** whatever the switch says: methods and paths, operation IDs, status codes, counts and durations, the names of types, clients, instances, stations and channels, and the content type and the error type that the server sent.
   The one object beyond these is the `JsonException` of the event `DeserialisationFailed`, whose message names the problem and the place in the JSON and not the body ([log events](../400-reference/105-log-events.md#events)).
   The events are in [AzuraCastLog.cs](../../src/AzuraCast.NET/Logging/AzuraCastLog.cs).
   No record takes an exception of the library's tree, because its `ToString()` holds text of the server ([the text of an exception](../400-reference/095-exceptions.md#the-text-of-an-exception)).
2. **No record of the category `AzuraCast.Api` at `Debug` or above carries the host, and a path is logged whole.**
   This replaces the rule of the [security page](080-security.md#logs-and-messages) that an address is logged up to its origin, and it covers only the calls of the client.
   The host stays out because it names the installation of a user.
   The path stays in with the path of the base address (`/radio/api/station/1/files`), because it helps to diagnose the prefix of a proxy and names no host.
3. **The address of an incoming webhook is never logged,** because it carries the secret of the receiver.
4. **The resilience events 2200 to 2204 name no host either,** and the keys of the resilience pipelines are opaque ([the named clients and their twins](../100-architecture/025-request-pipeline.md#the-named-clients-and-their-twins)).
   The category `Polly`, which the telemetry of Polly writes for the same pipelines, is outside this promise.
   It attaches the exception of a failed attempt, whose message can name the host, such as `No such host is known. (<azuracast host>:443)`.
   A consumer whose log leaves the machine filters that category ([log events](../400-reference/105-log-events.md#levels)).
5. **An excerpt of a body is allowed in a property of its own (`ResponseExcerpt`),** for an answer of the server and for the body of an incoming webhook, but never in an exception message or a log record of the library, because a consumer decides alone what to do with it.
6. **The named clients of the library drop the logging handlers of `IHttpClientFactory`** ([AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs)).
   On net10.0 the trace records of those handlers carry every request header unredacted, `X-API-Key` included (found on 2026-12-11).
   The `Trace` events of the library replace them.

## Spans and metrics

1. **A span and a measurement carry only fixed names,** as for every [trace and metric](080-security.md#logs-and-messages).
   [AzuraCastTelemetry.cs](../../src/AzuraCast.NET/Telemetry/AzuraCastTelemetry.cs) takes the operation name, the HTTP method, the path template and the type name of an exception.
2. **A status description and an exception event stay out for the same reason** ([telemetry](../400-reference/115-telemetry.md#tags)).
3. **The spans and metrics of `System.Net.Http` are outside this promise,** because .NET puts the host on both and the filled-in path on the spans.
   A consumer adds them only where the traces may hold that.
