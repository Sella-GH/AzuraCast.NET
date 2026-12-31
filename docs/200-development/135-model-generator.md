---
title: Run the model generator and add a patch
type: guide
summary: Regenerate the models, the enums and the JSON context from the OpenAPI snapshot, fix a document defect with a patch, and add a rule to the generator when a whole class of schemas needs one.
audience: [agent, human]
covers: [tools/AzuraCast.NET.ModelGenerator/**, tests/AzuraCast.NET.ModelGenerator.Tests/**, openapi/patches.yml, src/AzuraCast.NET/**/*.g.cs, tests/AzuraCast.NET.Tests/Contract/SchemaTypes.g.cs, .editorconfig]
last_reviewed: 2026-12-31
status: current
---

# Run the model generator and add a patch

The response records, the request records, the enums and the JSON context of the library are written by [tools/AzuraCast.NET.ModelGenerator/](../../tools/AzuraCast.NET.ModelGenerator/), not by hand.
It reads the snapshot [openapi/openapi.yml](../../openapi/openapi.yml), applies the overlay [openapi/patches.yml](../../openapi/patches.yml) and writes the shape of [Serialisation](../100-architecture/055-serialisation.md).
Run it after a change to the snapshot, the patches or the generator, and commit its output in the same change, so that every change to a model is a reviewable diff.

## Before you start

- Finish the [setup](005-setup.md).
- Never edit a file whose name ends in `.g.cs`: the next run overwrites it, and a wrong model is fixed by a patch or a rule of the generator.
- The committed output is analysed like hand-written code: the [.editorconfig](../../.editorconfig) sets `generated_code = false` for `src/**.g.cs` and `tests/**.g.cs`, and the build must end with 0 warnings ([the rule that generated files are analysed like hand-written code](../000-handbook/125-json-and-build-rules.md#generated-code)).

## Steps

### Run the generator

From the repository root:

```bash
dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release
```

It writes one file per type into the area folders of [src/AzuraCast.NET/](../../src/AzuraCast.NET/), the context into [AzuraCastJsonContext.g.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.g.cs) and the table of the contract tests into [SchemaTypes.g.cs](../../tests/AzuraCast.NET.Tests/Contract/SchemaTypes.g.cs).
It deletes a generated file that it no longer writes, and leaves every file without its marker alone.
`--root <path>` runs it against another checkout; the [update script](../500-operations/105-openapi-snapshot.md) uses that for its worktree.

### Read the report

Read what it prints: the skipped schemas, the properties read as Unix seconds, the unions and the compositions that stay a `JsonElement`, and the counts.
A section appears only when it has an entry, so on the current snapshot the report shows no compositions read as `JsonElement` and no list of [remaining defects](#remaining-defects-of-the-document).
It stops with an error when a new schema needs a choice of yours, for example when two schemas would get the same type name.
It also stops on input that it cannot describe correctly, such as a parameter that a patch adds although the document has gained it, an inline object as a whole answer or a discriminator without a mapping.
The message names what it stopped on and, for most inputs, what to change.

### Run the generator a second time

Run it a second time: it must write 0 files, because the output is deterministic.

### Build and test

Build and test, as [Build, pack and test](025-build-and-test.md) describes; the fixture and contract tests read every model through the context.
[`CommittedModelsTests`](../../tests/AzuraCast.NET.ModelGenerator.Tests/CommittedModelsTests.cs) runs the generator on the committed snapshot and patches and compares every file with the committed one byte for byte, the table [SchemaTypes.g.cs](../../tests/AzuraCast.NET.Tests/Contract/SchemaTypes.g.cs) included.
It names each file that differs, is missing, or is left over (a committed `*.g.cs` with the generator marker that the generator no longer writes), so a hand edit or a changed rule or patch without a regeneration fails it.

## Where the output goes

- A model goes into the folder of the operations that use it, by the operation's tag: `Stations: Media` into `Stations/Media/`, `Administration: Users` into `Admin/Users/`.
  A model that one area uses lives in the nearest common folder of that area, one that several top-level areas use, or that no operation reaches, lives in the root folder, and the namespace follows the folder ([namespaces](../000-handbook/075-library-layout.md#namespaces)).
- An enum schema that a parameter refers to with `$ref` is placed by the operations that take the parameter, so that a client method can take the enum: [`AzuraCastStationMediaSortField`](../../src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaSortField.g.cs) is in `Stations/Media/`.
  The request description still types the parameter as text, and an enum written into the parameter itself gives no type.
- The now-playing models are pinned to `PublicApi/NowPlaying/` and the podcast models to `Stations/Podcasts/`, by the folder overrides of the generator.
- A request record per write operation with a JSON body is named after the resource and the verb: [`AzuraCastStationCreateRequest`](../../src/AzuraCast.NET/Admin/Stations/AzuraCastStationCreateRequest.g.cs) for a `POST`, [`AzuraCastStationUpdateRequest`](../../src/AzuraCast.NET/AzuraCastStationUpdateRequest.g.cs) for a `PUT` or a `PATCH`.
  It writes only the properties that were set, so a property set to `null` is sent as `null` and one left out is omitted.
  A body that is only a map of free keys is sent as a dictionary, without a record.
  A name that the rule gives twice or badly is set in `RequestNameOverrides` of the generator, keyed by operation ID (`putMe` is [`AzuraCastAccountMeUpdateRequest`](../../src/AzuraCast.NET/Account/AzuraCastAccountMeUpdateRequest.g.cs)).
  A part of a request that is a record of its own ends in `Request` without a verb ([`AzuraCastStationBackendConfigurationRequest`](../../src/AzuraCast.NET/AzuraCastStationBackendConfigurationRequest.g.cs)).
- A request description per operation, and a second one for the page of a paged list, goes into one `internal static class` per area folder, in `*Operations.g.cs` ([StationsMediaOperations.g.cs](../../src/AzuraCast.NET/Stations/Media/StationsMediaOperations.g.cs), and [RootOperations.g.cs](../../src/AzuraCast.NET/RootOperations.g.cs) in the root folder).
  The type information of a request record is the static property of the context (`AzuraCastJsonContext.AzuraCastStationUpdateRequest`), because it uses no instance data (CA1822); that of any other type is a property of `AzuraCastJsonContext.Default`.
  Each member is named after the operation ID and holds data only: the method, the path template, the scope, whether the key is sent, the path and query parameters, the kind of body (none, JSON, multipart) and of answer (none, status, JSON, text, binary), and the `JsonTypeInfo<T>` of a JSON body and answer from the JSON context.
  The shared types are hand-written in [Operations/](../../src/AzuraCast.NET/Operations/).
  An operation with [`x-pagedAnswer`](#fix-a-document-defect-with-a-patch) gets two: one without the parameters `per_page` and `page` for the whole list, and one whose name ends in `Page`, which has them and answers an [`AzuraCastPage<T>`](../../src/AzuraCast.NET/AzuraCastPage.cs).
  [PagedOperations.cs](../../tools/AzuraCast.NET.ModelGenerator/PagedOperations.cs) writes both and registers the page of each row type in the JSON context.
- Every parameter name of the descriptions (path, query and form part) becomes a constant of the one `internal static class AzuraCastParameterNames` in [AzuraCastParameterNames.g.cs](../../src/AzuraCast.NET/Operations/AzuraCastParameterNames.g.cs), in order of the name and named in `PascalCase` (`station_id` is `StationId`); the client methods pass these constants to the request builder.

## How a model is written

- A response record is a `sealed record class`, and so is a derived type of a polymorphic schema.
  The base of a polymorphic request is an `abstract record class` with a `private protected` `IsPropertySetCore`, so that only the derived records are created.
  The base of a polymorphic response stays a concrete `record class`, because a type that the document does not list is read as the base.
- A response property is `required` only when the document lists it and does not allow null, and it is nullable wherever the document allows null.
- A `number` is a `double`, an integer a `long`, a string a `string` (an ID or an IP address that the document types as a string stays one), a `date-time` a `DateTimeOffset`, an array an `IReadOnlyList<T>` and a map an `IReadOnlyDictionary<string, T>`.
  A schema that resolves to `DateTime` stops the generator, because a point in time is a `DateTimeOffset` ([points in time](../000-handbook/115-coding-rules-and-analysers.md#points-in-time)).
- The text of a record leaves out passwords, keys and tokens ([how a new property is decided](#how-a-new-property-is-decided)).
  A record that holds one gets a `PrintMembers` that writes the other properties in the form of the compiler, and a record without one keeps the text of the compiler.
- A summary is one sentence ending with a full stop; the further sentences of the description, and for an operation its method and path, go into `<remarks>`.
  Markdown backticks of a description become `<c>`.
- The document describes no enum value, so the summary of each enum member comes from [EnumTexts.cs](../../tools/AzuraCast.NET.ModelGenerator/EnumTexts.cs): one sentence that says what the value means to a user, written from the AzuraCast source of the snapshot (the PHP enum, the code that reads the value, and the labels and help texts of the web interface).
  An enum whose schema has no description takes its summary from the same table, and a description of the document wins.
  A value or an enum without a sentence stops the generator, and so does a sentence that no enum needs, so a new value of an AzuraCast release gets its sentence before the models are generated.
- The real host name of a URL or an e-mail address in an `<example>` of the document is written as `example.com`.
  An IP address, `localhost`, a host name that is reserved for examples and a host name that stands alone stay.

## What the generator writes so that the code passes the analysers

The generator writes the form that a person would write, so a new rule of the analysers is met in the generator, never by a section of the `.editorconfig` for generated files:

- The header is the marker line `// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.`, without `// <auto-generated/>` and without `#nullable enable`, because the project has nullable annotations on.
- Inline code in a comment is `<c language="text">...</c>`, and a C# keyword is `<see langword="..."/>` (MA0219, MA0154).
- A property with a default is written with its accessors on their own lines, a type without members ends in `;` instead of empty braces, and a call with several arguments names every argument and, when the arguments stand on several lines, has its parentheses on their own lines (RUL0006, MA0003, RCS0025, RCS0062, MA0206).
- A default dictionary names its comparer (`new Dictionary<string, string>(StringComparer.Ordinal)`, MA0002).
- A union is a `public readonly union` (IDE0250) and carries a `[SuppressMessage]` for CA1815, because the compiler writes its struct ([Generated unions](../400-reference/155-generated-unions.md)).
- Where the API contradicts a design rule, the generator suppresses the finding with the texts and the date of [GeneratedSuppressions.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratedSuppressions.cs) ([which rules and where](../000-handbook/125-json-and-build-rules.md#generated-code)).

## How a new property is decided

[SecretProperties.cs](../../tools/AzuraCast.NET.ModelGenerator/SecretProperties.cs) holds the table of the properties that are secrets and of those that only look like one.
An entry is a wire name, or a schema and a wire name with a dot between them when one schema differs from the others.

A property whose name has a word such as `password`, `token`, `key` or `auth`, or that the document marks as `writeOnly`, needs an entry.
Without one the generator stops and names the schema and the property.
Read what the server puts into the property, then add it to `Secrets`, or to `Others` with a short reason.

The words cannot find every secret, so read each new string or `JsonElement` property of a new snapshot.
An address that carries a token, a configuration as raw JSON and a generated configuration file are secrets whatever their names say.
A dictionary or a list writes only its type name, and a property that holds a record leaves the decision to the properties of that record.

A property with `format: password` is left out without an entry, but add one all the same, because [`RecordTextTests`](../../tests/AzuraCast.NET.Tests/RecordTextTests.cs) checks the text of every public record against the table alone.
Those tests compile the file of the table, so it uses nothing but the framework.
A hand-written record that holds a secret declares its own `PrintMembers` and gets an entry too.

## Properties of several kinds of value

Such a property is a C# 15 union, or stays a `JsonElement` where no union can tell the cases apart ([Generated unions](../400-reference/155-generated-unions.md)).

## Fix a document defect with a patch

A defect of the document, such as a wrong type, a missing property or a broken reference, is fixed in [openapi/patches.yml](../../openapi/patches.yml), an [OpenAPI Overlay](https://spec.openapis.org/overlay/v1.0.0.html) document.
A patch follows [the rule for patches](../000-handbook/125-json-and-build-rules.md#json-and-serialisation).

1. Find the evidence: a recorded fixture, or the AzuraCast source at the commit of [openapi/upstream-commit.txt](../../openapi/upstream-commit.txt) ([the source before a server](../000-handbook/015-gate-and-upstream.md#the-azuracast-project)).
2. Add an action with a `target` (a JSONPath into the document), `update` or `remove`, and a `description` that names the operation or schema, what is wrong, the evidence with its file and line, and what the patch does.
3. Run the generator and the tests.
   The generator stops with the overlay's message, and the patched-document tests fail, when an action matches no node or leaves a warning.
   A property inherited through `allOf` sits under `allOf[<n>].properties`, not under `properties`.

A record property that the document neither requires nor allows to be null is written nullable until a fixture proves that the server always sends it.
Then a patch adds the name to `x-responseRequired` of the schema (not to `required`, which would also make the request records require it), and the description names the fixture and the JSON path.

A fact about the answer of the server that a request record must not carry, such as an empty array where the answer holds an object, goes into the extension `x-responseRemark` of the property schema.
Its sentence is appended to the description of the property in the answer types only, so it lands in the `<remarks>` there and the request records leave it out.

An operation whose list the server pages is marked with the extension `x-pagedAnswer: true`, beside references to the shared parameters `PerPage` and `PageNumber`, which the document declares for no operation.
With `per_page` the server answers one page with the totals, the links and the rows, and without it the plain list of the schema, so the generator describes both.
It stops when the mark has another value, a paging parameter is missing or the answer is no JSON list.

A parameter that the server reads and the document does not declare, such as the sorting of a list, is added to the operation.
Parameters of several lists are shared under `components.parameters` (`SearchPhrase`, `SortOrder`, `RangeStart`, `RangeEnd`), and the values of a sorting or a filter are an enum schema under `components.schemas` that the parameter refers to, with a sentence for each value in [EnumTexts.cs](../../tools/AzuraCast.NET.ModelGenerator/EnumTexts.cs).
Name the code of AzuraCast that maps the values, and try each value on the server: the sort field `is_explicit` of the podcast episodes is in the source of 0.24.4 and answered 500 on 2026-12-30.

The update pull request of a new snapshot lists the patches that no longer match, so a defect that AzuraCast has fixed shows up there.
It leaves the models as they were then, because the generator refuses such a patch, so remove or correct the patch on the branch of the update and run the generator.

A webhook is polymorphic on `type` and ignores an unknown discriminator, so a new connector type is read as the base.
The document types `config` as an untyped array, so [openapi/patches.yml](../../openapi/patches.yml) adds one configuration schema for each webhook type, read from the AzuraCast connectors, and the discriminator.

## Remaining defects of the document

The generator lists the operations that a description cannot type correctly under "Operations that a request description cannot type correctly (must be empty)":

- A `GET` typed only as `Api_Status`.
- An operation without a 2xx answer.
- A JSON answer without a schema.
- A write without a body that is not in `WritesWithoutBody` with its evidence, and an entry there whose operation is no such write any more.
- A body on a method that has no request type, a body that is neither JSON nor multipart, and a multipart body whose parts stand in an `allOf`.

The list must be empty: [`PatchedDocumentDescriptionTests`](../../tests/AzuraCast.NET.ModelGenerator.Tests/PatchedDocumentDescriptionTests.cs) fails otherwise, and also fails when `WritesWithoutBody` lists an operation that the document does not have.
[`RequestDescriptionTests`](../../tests/AzuraCast.NET.Tests/Contract/RequestDescriptionTests.cs) fails when an operation is not described exactly once for its whole answer, or a paged one not exactly once more for its page.
Fix an entry with a patch that cites the AzuraCast source, for a write that reads no body with an entry of `WritesWithoutBody`, or, for a `GET` whose answer is a redirect to an image or another binary that the client follows, with an entry of `RedirectsToBinary`.
The request description types the answer of such an operation as binary, and the generator stops when the operation does not exist or documents a 2xx answer itself.
The tables `TagScopes` and `OperationScopes` give the scope of each operation.
A new tag needs an entry in `TagFolders`, and one in `TagScopes` or an entry in `OperationScopes` for each of its operations.
A name in `x-responseRequired` that matches no property of the flattened schema stops the generator.

## Add a rule to the generator

A whole class of schemas that need the same treatment gets a rule in [GeneratorRules.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratorRules.cs) instead of one patch each.
Its tables hold:

- The skipped web-interface schemas and the folder overrides.
- The overrides of names and request names, and the names of the inline enums and of the members of integer enums.
- The scopes, the writes without a body and the redirects to a binary answer.
- The properties read as Unix seconds, as an empty-array object, as an enum list that skips unknown entries or as an enum setting that reads an unknown value as its default, the texts that the server takes from the keys of a PHP array, and the open sets read as strings.
- The server-owned fields that requests leave out.

Server-owned fields (`id`, `links`, computed values) are left out of the request records, because the server sets them.
A property that the document marks as `writeOnly` is left out of the answer records, because the server reads it and never sends it.
An open set such as a time zone or a locale is a `string`, because a new value must never break a whole response.

1. Add the entry with a one-line reason.
2. Add a test to [tests/AzuraCast.NET.ModelGenerator.Tests/](../../tests/AzuraCast.NET.ModelGenerator.Tests/): a small document in, the expected C# out.
3. Run the generator, the generator tests and the library tests.

## When a model needs a converter

A property needs a converter when the server writes a value that the options of the context cannot read, such as Unix seconds or PHP's `[]` for an empty map.
[Add a converter to the model generator](145-add-a-converter.md) lists the converters, the properties that the generator gives them and the steps to add one.

## Check the result

```bash
dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release
dotnet test --solution AzuraCast.NET.slnx -c Release
```

A second run of the generator reports `0 written, 0 deleted`, and on a clean checkout of `main` the first run already does.

## Related

- [Serialisation](../100-architecture/055-serialisation.md)
- [Add a converter to the model generator](145-add-a-converter.md)
- [Generated unions](../400-reference/155-generated-unions.md)
- [Union measurements](../400-reference/125-union-measurements.md)
- [Build, pack and test](025-build-and-test.md)
