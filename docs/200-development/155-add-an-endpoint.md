---
title: Add an endpoint
type: guide
summary: Cover a new AzuraCast operation with a client method, from the OpenAPI snapshot through the area interface, the fixture and the test to the coverage page.
audience: [agent, human]
covers: [openapi/**, src/AzuraCast.NET/**/*Api.cs, src/AzuraCast.NET/**/*Operations.g.cs, src/AzuraCast.NET/Operations/**, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/Http/AzuraCastHttpSender.cs, src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs, tests/AzuraCast.NET.Tests/Contract/OperationCoverageTests.cs, tests/AzuraCast.NET.Tests/Contract/OpenApiOperations.cs, tests/AzuraCast.NET.ModelGenerator.Tests/PatchedDocumentDescriptionTests.cs, tests/AzuraCast.NET.Tests/Root/ListQueryTests.cs, tests/AzuraCast.NET.Recorder/operations.json, tools/AzuraCast.NET.ModelGenerator/GeneratorRules.cs, src/AzuraCast.NET/Http/AzuraCast*Argument.cs, src/AzuraCast.NET/Stations/Reports/AzuraCastStationReportsOverviewQuery.cs, tests/AzuraCast.NET.Tests/CallAssert.cs, tests/AzuraCast.NET.Tests/Contract/ExampleTests.cs, tests/AzuraCast.NET.Tests/Stations/Reports/StationReportsRangeTests.cs]
last_reviewed: 2026-12-31
status: current
---

# Add an endpoint

Use this guide when AzuraCast has an operation that the client does not call yet, or when a new snapshot brings one.
After it, one method of an area interface sends the request (two for a list that the server pages), a fixture and a test prove it, and [the coverage pages](../400-reference/065-endpoint-coverage.md) list it.

## Before you start

- Finish the [setup](005-setup.md) and read [Build, pack and test](025-build-and-test.md).
- Know the `operationId` of the operation: it is in [openapi/openapi.yml](../../openapi/openapi.yml) under its path.
  The client has one method per operation, and a second one for the page of a paged list.
  [OperationCoverageTests.cs](../../tests/AzuraCast.NET.Tests/Contract/OperationCoverageTests.cs) fails when an operation has no method, a method names an unknown operation, two methods claim one for the same kind of answer or a paged operation lacks one of its two.
- Know which area the operation belongs to: its tag in the document gives the folder ([where the output goes](135-model-generator.md#where-the-output-goes), [folders](../000-handbook/075-library-layout.md#folders)).
- A server at the version of the snapshot, if you record a fixture ([Record test fixtures](055-record-fixtures.md)).

## Steps

### Bring the operation into the document

Bring the operation into the document.
When AzuraCast has released it, follow [Update the OpenAPI snapshot](../500-operations/095-update-the-openapi-snapshot.md), then work on the branch `openapi/update` in a worktree of its own.
When the document describes it wrongly, add a patch to [openapi/patches.yml](../../openapi/patches.yml) as [Fix a document defect with a patch](135-model-generator.md#fix-a-document-defect-with-a-patch) says.

### Run the generator

Run the generator and read its report:

```bash
dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release
```

It writes the request description of the operation into the `*Operations.g.cs` of the area folder, the models and request records it uses, and their registration in the JSON context ([the guide](135-model-generator.md)).
Never edit a `*.g.cs` file.
An operation with a new tag stops the generator until `TagFolders` in [GeneratorRules.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratorRules.cs) names its folder, and `TagScopes` or `OperationScopes` its scope.

### Handle the coverage test

If the operation was new to the document, the coverage test now fails with the line to add to [openapi/uncovered-operations.txt](../../openapi/uncovered-operations.txt).
Leave it out when you add the method in the same change; the file is empty today, and it must hold exactly the operations without a method, sorted ordinally.
Tests also pin counts.
A new operation changes `OperationCount` in [OpenApiOperations.cs](../../tests/AzuraCast.NET.Tests/Contract/OpenApiOperations.cs).
One with examples changes the count in [ExampleTests.cs](../../tests/AzuraCast.NET.Tests/Contract/ExampleTests.cs).
A new paged list with a query changes the count in [ListQueryTests.cs](../../tests/AzuraCast.NET.Tests/Root/ListQueryTests.cs).

### Add the method to the interface

Add the method to the interface of the area, for example [IAzuraCastStationQueueApi.cs](../../src/AzuraCast.NET/Stations/Queue/IAzuraCastStationQueueApi.cs):
- Name it by what it does (`ListAsync`, `GetAsync`, `DeleteAsync`), not by the operation ID, end an asynchronous method in `Async` and give it the parameters that the [public API rules](../000-handbook/130-csharp-libraries.md#public-api) ask for.
- Document it in [the form of a client method](../000-handbook/055-xml-documentation.md#the-form-of-a-client-method).

### Implement the method

Implement it in the internal class of the area, [AzuraCastStationQueueApi.cs](../../src/AzuraCast.NET/Stations/Queue/AzuraCastStationQueueApi.cs), with the `AzuraCastOperation` mark of the operation ID, `<inheritdoc/>`, and the same parts as the methods next to it:

```csharp
/// <inheritdoc/>
[AzuraCastOperation("deleteQueueItem")]
public async Task DeleteAsync(long queueItemId, CancellationToken cancellationToken = default)
{
    AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsQueueOperations.DeleteQueueItem);
    builder.With(AzuraCastParameterNames.StationId, station.PathValue);
    builder.With(AzuraCastParameterNames.Id, queueItemId);
    await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
}
```

- The method never resolves a connection: the send method of the context does so with the scope of the description after the builder holds every value, so the argument checks run first ([clients](../100-architecture/015-clients.md#how-an-area-method-is-built)).
  A public or administration method that takes a station reference calls `ArgumentNullException.ThrowIfNull` first, and a text path argument goes through [`AzuraCastPathArgument.ThrowIfInvalid`](../../src/AzuraCast.NET/Http/AzuraCastPathArgument.cs).
  A method that checks an argument is not `async`: it checks and then returns the task of a private method with `Core` before `Async` in its name, directly below it ([waiting for a task](../000-handbook/250-csharp-async.md#waiting-for-a-task)).
- The two type arguments of [AzuraCastRequestBuilder](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs) are the body and the response type of the description ([`AzuraCastNoContent`](../../src/AzuraCast.NET/Operations/AzuraCastNoContent.cs) for none).
- `With` fills each path and query parameter, naming it with a constant of [`AzuraCastParameterNames`](../../src/AzuraCast.NET/Operations/AzuraCastParameterNames.g.cs), `WithBody` a JSON request record, `WithFile` and `WithText` the parts of a multipart body.
- The send method of the context follows the response kind of the description: `SendAsync` for JSON, `SendCheckedAsync` for a batch answer with its own `success`, `SendStatusAsync` for the status body that most writes answer, `SendTextAsync`, `SendNoContentAsync` and `SendDownloadAsync` ([AzuraCastClientContext.cs](../../src/AzuraCast.NET/AzuraCastClientContext.cs)).
  Each passes the request to the method of the same name of [AzuraCastHttpSender.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpSender.cs), except `SendCheckedAsync`, which sends with `SendAsync` and then checks `success`.
- Add no handling of errors: the sender maps every error answer to an exception.
A method that only calls another one, or sends no request of an operation, carries no mark, and [the coverage page](../400-reference/065-endpoint-coverage.md#methods-without-an-operation-of-their-own) lists them.

### Add the page method of a paged list

The server pages many of its lists, although the document declares no paging parameter.
Such an operation has two methods: one for the whole list, and one named `List...PageAsync` that takes an [`AzuraCastPageRequest`](../../src/AzuraCast.NET/AzuraCastPageRequest.cs) and returns an [`AzuraCastPage<T>`](../../src/AzuraCast.NET/AzuraCastPage.cs).
Every list that the server pages gets the page method, also one that rarely fills a page, so callers meet one rule without exceptions.
The caller writes the loop over the pages, as [the guide](../300-guides/lists-and-filters.md#read-page-by-page) shows: add no method that requests page after page, because it hides many requests, and rows can come twice or be missed while the list changes.

- Mark the operation in [openapi/patches.yml](../../openapi/patches.yml) with `x-pagedAnswer: true` and references to the parameters `PerPage` and `PageNumber`, with the evidence of the paging in the description, as [the generator guide](135-model-generator.md#fix-a-document-defect-with-a-patch) says, then run the generator again.
- Give the page method the mark `[AzuraCastOperation("<operationId>", IsPage = true)]`, check the page with `ArgumentNullException.ThrowIfNull` before the asynchronous part, take the description whose name ends in `Page`, and pass the request to `WithPage`, as `ListPageAsync` in [AzuraCastStationQueueApi.cs](../../src/AzuraCast.NET/Stations/Queue/AzuraCastStationQueueApi.cs) does.
- Record a fixture of a page with `per_page` and `page` in its path, without a key for a public operation.

### Add the query of a list

A list that the server searches, sorts or filters takes its optional parameters as one record named after the area and the method, such as [`AzuraCastStationQueueListQuery`](../../src/AzuraCast.NET/Stations/Queue/AzuraCastStationQueueListQuery.cs), and the method of the whole list and the page method take the same record before the token.

- The AzuraCast document declares few of these parameters, so read the controller of the operation, try each parameter on the server and add the missing ones with a patch ([how](135-model-generator.md#fix-a-document-defect-with-a-patch)).
- Name the properties `SearchPhrase`, `SortBy` and `SortOrder`, and leave `SortBy` out where the server sorts by one field alone: `WithSortOrder` sends the field with the direction.
- Say in the `<remarks>` of each property what the server defaults to, and in the summary of `SearchPhrase` which fields it covers.
- A range calls [`AzuraCastDateRangeArgument.ThrowIfEndWithoutStart`](../../src/AzuraCast.NET/Http/AzuraCastDateRangeArgument.cs), because the server swaps an end that stands alone with the start of today, or ignores it for the listeners and the public schedule.
- Add the list to [ListQueryTests.cs](../../tests/AzuraCast.NET.Tests/Root/ListQueryTests.cs), which fails when a paged list has a parameter that no row sends.

The overview reports of a station share one record, [`AzuraCastStationReportsOverviewQuery`](../../src/AzuraCast.NET/Stations/Reports/AzuraCastStationReportsOverviewQuery.cs), so a caller reads a whole dashboard with one object.
A parameter that only one of them reads goes into that record too, and its `<remarks>` name the method that sends it, as those of `Type` do.
[StationReportsRangeTests.cs](../../tests/AzuraCast.NET.Tests/Stations/Reports/StationReportsRangeTests.cs) fails when an overview report has no row there.

### Record the fixtures

Record the fixtures of the operation, as [Record test fixtures](055-record-fixtures.md) describes: add an entry to [operations.json](../../tests/AzuraCast.NET.Recorder/operations.json) for the success answer and one for each error that a test shows, then run the recorder, after the warning of its [Run the recorder](055-record-fixtures.md#run-the-recorder):

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release
```

Review what changed in [tests/AzuraCast.NET.Tests/Fixtures/](../../tests/AzuraCast.NET.Tests/Fixtures/) with `git status` and `git diff` before you commit it, and keep what [Review the changed fixtures](055-record-fixtures.md#review-the-changed-fixtures) says.

### Add the test

Add the test next to those of the area, as [StationQueueApiTests.cs](../../tests/AzuraCast.NET.Tests/Stations/Queue/StationQueueApiTests.cs) does.
Load the fixture with [`RecordedAzuraCastClient.FromFixtures`](../../tests/AzuraCast.NET.Tests/RecordedAzuraCastClient.cs), call the method, assert the request with [`CallAssert.Sent`](../../tests/AzuraCast.NET.Tests/CallAssert.cs) (method and path) and a few values of the answer.
A method that names a record needs a row in the not-found test of its area instead, such as `AMissingRecordIsANotFoundExceptionOfEveryMethodThatNamesAFileAsync` in [StationMediaApiTests.cs](../../tests/AzuraCast.NET.Tests/Stations/Media/StationMediaApiTests.cs), when the method does nothing but send: the row checks the method, the path and the ID, and what reads an answer has tests of its own.
Write a test of its own for what the method does beyond that, such as a value that it converts, a header that it reads or a check of an argument.
An ID of zero or less, a missing or empty text, a missing file and a call without its query need no test of their own, because [PathArgumentTests.cs](../../tests/AzuraCast.NET.Tests/Contract/PathArgumentTests.cs) checks them for every method.
Add no test for an error that every call maps in the same way, such as a refused key, because [ErrorsMapperMatrixTests.cs](../../tests/AzuraCast.NET.Tests/Errors/ErrorsMapperMatrixTests.cs) holds the answers with their exceptions.

### Update the documents

Update the documents that describe the change, and write a guide if the operation brings a task of its own.
The row of the operation goes into [Endpoint coverage](../400-reference/065-endpoint-coverage.md), [of the station scope](../400-reference/075-endpoint-coverage-stations.md) or [of the station content](../400-reference/145-endpoint-coverage-station-content.md).
The counts stand in [Coverage](../400-reference/065-endpoint-coverage.md#coverage).
A new document also needs the [documentation index](../README.md) [generated again](../000-handbook/030-documentation.md#the-index).

### Run the local check

GitHub runs the local check for the pull request, and the full run on your machine before the push is optional ([CI and the local check](../500-operations/005-ci.md#the-local-check)):

```bash
pwsh scripts/Invoke-LocalCheck.ps1
```

## Check the result

Run the coverage test alone while you work; `--filter` selects tests by name on the Microsoft.Testing.Platform runner of this repository ([global.json](../../global.json)):

```bash
dotnet test --project tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj -c Release --filter "FullyQualifiedName~OperationCoverageTests"
```

The tests of the class pass on net10.0 and net11.0, so the operation has its method, or its two for a paged list, and `uncovered-operations.txt` is right.
Then run the whole suite once, which also reads every fixture through the models and scans it for leaks:

```bash
dotnet test --solution AzuraCast.NET.slnx -c Release
```

Last run the local check, which builds Debug and Release with 0 warnings and publishes the AOT check.

## Related

- [Run the model generator and add a patch](135-model-generator.md)
- [Record test fixtures](055-record-fixtures.md)
- [Endpoint coverage](../400-reference/065-endpoint-coverage.md)
- [Layout of the library](../000-handbook/075-library-layout.md)
