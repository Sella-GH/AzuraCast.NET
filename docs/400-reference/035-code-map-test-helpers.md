---
title: Code map of the test helpers
type: reference
summary: The helpers that the tests share, such as the handlers, hosts, fixtures and sample records, with what each one gives.
audience: [agent, human]
covers: [tests/**/*.cs]
last_reviewed: 2026-12-24
status: current
---

# Code map of the test helpers

This page continues the [code map of the generator, tests and scripts](015-code-map-tooling.md) with the helpers of the tests.
Search this list before writing a test helper ([shared helpers](../000-handbook/070-code-layout.md#shared-helpers)), and put a helper that several test projects need into [tests/AzuraCast.NET.Testing/](../../tests/AzuraCast.NET.Testing/).

| Helper | What it gives |
|---|---|
| [RecordedResponseHandler](../../tests/AzuraCast.NET.Testing/RecordedResponseHandler.cs), [AddRecordedResponses](../../tests/AzuraCast.NET.Testing/RecordedResponseHandlerExtensions.cs) | A handler that serves recorded responses by method and path and lists the requests it received, and the call that makes it the primary handler of a registered client |
| [RecordedFixture](../../tests/AzuraCast.NET.Testing/RecordedFixture.cs), [RecordedRequest](../../tests/AzuraCast.NET.Testing/RecordedRequest.cs) | One recorded call with its response, and a request that the handler received |
| [HttpLocalServer](../../tests/AzuraCast.NET.Testing/HttpLocalServer.cs), [HttpLocalResponse](../../tests/AzuraCast.NET.Testing/HttpLocalResponse.cs), [HttpSeenRequest](../../tests/AzuraCast.NET.Testing/HttpSeenRequest.cs) | A server on the loopback address with real sockets that reads a body with a length or in chunks, answers through a function or fixed answers per path (`Answer`, with `{key}` for the key of the request), lists the requests it saw (`Seen`, `RequestOf`, `KeyOf`) with the host test `IsAtHost`, for the tests of the real primary handler and of the recorder |
| [FixtureStore](../../tests/AzuraCast.NET.Testing/FixtureStore.cs) | Reads, lists and writes the fixture files |
| [ResponseAnonymiser](../../tests/AzuraCast.NET.Testing/ResponseAnonymiser.cs), [DocumentationRanges](../../tests/AzuraCast.NET.Testing/DocumentationRanges.cs) | The placeholders of a fixture, and the one definition of a documentation address, a documentation domain and the patterns that find an address, which the anonymiser and the leak scan share |
| [FixtureFiles](../../tests/AzuraCast.NET.Tests/FixtureFiles.cs) | The fixture folder of the test output, `Read(name)` for a committed fixture and `FileNames()` for the list of them |
| [RecordedAzuraCastClient](../../tests/AzuraCast.NET.Tests/RecordedAzuraCastClient.cs) | A client of the public factory whose server is recorded responses, with the key, the name of the key header and the address that it uses, and `FromFixtures(names)` |
| [RecordedClientHost](../../tests/AzuraCast.NET.Tests/RecordedClientHost.cs) | A named `HttpClient` from `IHttpClientFactory` whose primary handler serves recorded responses |
| [RecordedKit](../../tests/AzuraCast.NET.Tests/RecordedKit.cs) | Builds a recorded client from committed and hand-built fixtures (`Create`) or from one answer that no fixture holds (`Answering`), and the fixtures of an image, a success status and a redirect |
| [CallAssert](../../tests/AzuraCast.NET.Tests/CallAssert.cs) | The one request that a client sent (`Sent`, `SentKey`, `AssertSentKey`), the check of the file part of a multipart upload (`AssertMultipartFile`) and the calls that reject a null, a string, a path value, a missing record, a denied key or an unsupported station |
| [NullArgument](../../tests/AzuraCast.NET.Tests/NullArgument.cs) | A null that the annotations forbid, for the test of an argument check |
| [PathTemplate](../../tests/AzuraCast.NET.Tests/PathTemplate.cs) | The names of the segments of a path template |
| [StreamText](../../tests/AzuraCast.NET.Tests/StreamText.cs) | Reads a stream to its end as text |
| [FixtureLeakScanner](../../tests/AzuraCast.NET.Tests/FixtureLeakScanner.cs) | Names the rule that a fixture breaks when it holds a key, an address or a host that is no placeholder |
| [HttpTestHost](../../tests/AzuraCast.NET.Tests/HttpTestHost.cs) | The clients of the library in a service collection of their own with a sender on top, the connection, the switch for sensitive data and the minimum log level, fast retries, a stalled answer, the check that a call runs out at its timeout and the sends of the status, a download and the directories |
| [HttpTimerClock](../../tests/AzuraCast.NET.Tests/HttpTimerClock.cs) | A fake clock that tells when the library has set a timer, so a test moves the time only after that |
| [HttpTestDescriptions](../../tests/AzuraCast.NET.Tests/HttpTestDescriptions.cs) | The description of a public operation without a body or a parameter, sent in place of a generated one |
| [HttpFakeHandler](../../tests/AzuraCast.NET.Tests/HttpFakeHandler.cs) | A primary handler that answers through a function of the test and lists the requests it saw, with `Answering`, `Respond`, `Json`, `Redirect`, `CreateUnavailable` and `CreateRetryLater` for the answers |
| [HttpSlowStream](../../tests/AzuraCast.NET.Tests/HttpSlowStream.cs), [HttpFailingStream](../../tests/AzuraCast.NET.Tests/HttpFailingStream.cs), [HttpForwardOnlyStream](../../tests/AzuraCast.NET.Tests/HttpForwardOnlyStream.cs), [HttpStallingTailStream](../../tests/AzuraCast.NET.Tests/Http/HttpStallingTailStream.cs), [ReadOnlyStream](../../tests/AzuraCast.NET.Tests/ReadOnlyStream.cs), [HttpDisposeTrackingContent](../../tests/AzuraCast.NET.Tests/Http/HttpDisposeTrackingContent.cs) | Streams and content for the failure cases: a stalled read, a failing read, a stream that cannot seek, a stream that serves its bytes and then stalls, the read-only base of these streams and a content that records its disposal |
| [RootTestKit](../../tests/AzuraCast.NET.Tests/RootTestKit.cs) | A service collection with fake logging, a fake server behind every registered client, servers that answer with directories or change their answer, the address and the key of a client, the options of a client and the sends through the context of an area class |
| [RootFailingResolver](../../tests/AzuraCast.NET.Tests/RootFailingResolver.cs) | A connection resolver that throws a given exception or supplies no connection |
| [LoggingTestKit](../../tests/AzuraCast.NET.Tests/LoggingTestKit.cs) | The fake key, host, query value and body text that no record at `Debug` or above may carry, the calls that send them, and the lookup of log records by event ID |
| [LoggingThrowingProvider](../../tests/AzuraCast.NET.Tests/LoggingThrowingProvider.cs) | A log provider that throws for chosen event IDs, which proves that a failing record changes no result of the library |
| [TelemetryRecorder](../../tests/AzuraCast.NET.Tests/Telemetry/TelemetryRecorder.cs), [TelemetryHost](../../tests/AzuraCast.NET.Tests/Telemetry/TelemetryHost.cs) | A listener of the spans and the durations with the check of the one span and measurement of a call, and a client whose fake host and key no telemetry may carry; a test class that listens joins the collection [TelemetryListening](../../tests/AzuraCast.NET.Tests/Telemetry/TelemetryListening.cs), because a listener hears the whole process |
| [ErrorsTestSupport](../../tests/AzuraCast.NET.Tests/Errors/ErrorsTestSupport.cs), [ErrorMatrixTests](../../tests/AzuraCast.NET.Tests/ErrorMatrixTests.cs) | The mapping of one recorded response and the check that a text holds no key, and the table-driven base of the error matrices |
| [StationMediaUploadSink](../../tests/AzuraCast.NET.Tests/Stations/Media/StationMediaUploadSink.cs) | A server that reads an upload without keeping it |
| [AdminResourceTestSupport](../../tests/AzuraCast.NET.Tests/Admin/AdminResourceTestSupport.cs) | The check of the one request of an administration call with its body and key |
| [LiveFeedHost](../../tests/AzuraCast.NET.Tests/LiveFeedHost.cs), [LiveFeedHandler](../../tests/AzuraCast.NET.Tests/LiveFeedHandler.cs), [LiveFeedFrames](../../tests/AzuraCast.NET.Tests/LiveFeedFrames.cs), [LiveFeedStream](../../tests/AzuraCast.NET.Tests/LiveFeedStream.cs) | A client on a fake clock with a scripted live feed, the frames of the recorded feed and the stream that a test writes into |
| [OpenApiOperations](../../tests/AzuraCast.NET.Tests/Contract/OpenApiOperations.cs), [PatchedOpenApiDocument](../../tests/AzuraCast.NET.Tests/Contract/PatchedOpenApiDocument.cs), [SchemaInstances](../../tests/AzuraCast.NET.Tests/Contract/SchemaInstances.cs), [RequestDescriptionList](../../tests/AzuraCast.NET.Tests/RequestDescriptionList.cs) | The operations of the patched document with their parameters, the document itself, a JSON value that fits a schema, and the request descriptions of the library |
| [ConverterSampleContext](../../tests/AzuraCast.NET.Tests/Serialization/ConverterSampleContext.cs), [UnixHolder](../../tests/AzuraCast.NET.Tests/Serialization/UnixHolder.cs), [DictionaryHolder](../../tests/AzuraCast.NET.Tests/Serialization/DictionaryHolder.cs), [ObjectHolder](../../tests/AzuraCast.NET.Tests/Serialization/ObjectHolder.cs), [FlavourHolder](../../tests/AzuraCast.NET.Tests/Serialization/FlavourHolder.cs), [StoredSettingsHolder](../../tests/AzuraCast.NET.Tests/Serialization/StoredSettingsHolder.cs) | The context that serialises the samples, and small records that each carry a converter of the library |
