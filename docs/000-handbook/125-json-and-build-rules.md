---
title: JSON and build rules of this repository
type: rules
summary: The JSON contexts and generated models, the converters, Native AOT checks, the analyser packages and the rules that are off, the banned symbols, generated code and Runtime Async.
audience: [agent, human]
covers: [Shared.Build.props, Shared.Build.targets, Directory.Build.props, Directory.Build.targets, Directory.Packages.props, .editorconfig, BannedSymbols.txt, BannedSymbols.Aot.txt, src/AzuraCast.NET/AzuraCastClientContext.cs, src/AzuraCast.NET/Public/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs, tests/AzuraCast.NET.Tests/RequestDescriptionList.cs, src/AzuraCast.NET/Serialization/AzuraCastJson.cs, src/AzuraCast.NET/Serialization/AzuraCastJsonContext.cs, src/AzuraCast.NET/Public/NowPlaying/Live/AzuraCastLiveJsonContext.cs, tests/AzuraCast.NET.Tests/RuntimeAsyncTests.cs, src/AzuraCast.NET/Telemetry/AzuraCastTelemetry.cs, src/AzuraCast.NET/Http/AzuraCastUploadProgress.cs, src/AzuraCast.NET/Serialization/*Converter.cs, src/AzuraCast.NET/AzuraCast.NET.csproj]
last_reviewed: 2026-12-25
status: current
---

# JSON and build rules of this repository

These rules complete the [C# rules for JSON, Native AOT and analysers](120-csharp-json-aot-and-analysers.md) with the contexts, the packages and the settings of this repository.

## The build files

1. **[Shared.Build.props](../../Shared.Build.props) and [Shared.Build.targets](../../Shared.Build.targets) hold the general settings of every project:** the language version, nullable, the analysis level, the errors, the banned symbols, the RUL analysers, the [files that a build writes](#files-that-a-build-writes) and Runtime Async.
2. **[Directory.Build.props](../../Directory.Build.props) and [Directory.Build.targets](../../Directory.Build.targets) import them first and add what depends on the library:** the root namespace, the settings for AOT and trimming, the metadata of the package and the invariant culture of a program.
   A value there wins over the general one, because it is set later.
3. **The [.editorconfig](../../.editorconfig) is divided in the same way.**
   The general settings stand between the lines `# Shared settings: start` and `# Shared settings: end`, and the sections for single folders follow below, so that they win.

## JSON and serialisation

1. **The library has two contexts, and both stay internal.**
   [`AzuraCastJsonContext`](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.cs) holds the models, and [`AzuraCastLiveJsonContext`](../../src/AzuraCast.NET/Public/NowPlaying/Live/AzuraCastLiveJsonContext.cs) the messages of the live feed.
   The [model generator](../200-development/135-model-generator.md) writes the registrations of the first into [AzuraCastJsonContext.g.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.g.cs), and the part written by hand holds the options.
   An application reaches those options through [`AzuraCastJson.Options`](../../src/AzuraCast.NET/Serialization/AzuraCastJson.cs), which are read-only, so it cannot change how the library reads.
   [Shared.Build.targets](../../Shared.Build.targets) turns the reflection of System.Text.Json off for every program of this repository, and a library leaves that switch to its consumer.
2. **The type-info property of a request record resolves through options with a contract modifier,** so the record writes only the properties that were set.
   A property of a source-generated context cannot be changed, so the model generator writes a property of its own over `GetTypeInfo<T>()`, and a missing registration of a request record does not fail the build.
   This departs from the rule that [every call passes a property of the context](120-csharp-json-aot-and-analysers.md#json-and-serialisation).
   The description of an operation reads that property, which throws for a missing registration, and [RequestDescriptionTests.cs](../../tests/AzuraCast.NET.Tests/Contract/RequestDescriptionTests.cs) goes through every description, so a test finds the gap.
3. **A model is generated, never written by hand.**
   A wrong model is fixed by a patch in [openapi/patches.yml](../../openapi/patches.yml) or a rule of the generator, never by editing a `*.g.cs` file, because the next run overwrites it.
4. **The generator follows the AzuraCast document whenever possible.**
   A patch may correct a fact that the server contradicts, such as a path, a type or a typo, and names its evidence in its description.
   It never reorganises the document, such as a tag, a name or a grouping, because the library would then no longer match what a user reads there.
   A fact that only an answer has, and that is our own, does not go onto a schema that requests share.
5. **The converters of our own are all in [Serialization/](../../src/AzuraCast.NET/Serialization/),** because the framework has none for these forms of the answers:

   - an empty array `[]` read as `null` where an object is expected
   - an empty array `[]` read as an empty dictionary
   - Unix seconds read as a `DateTimeOffset`
   - a setting with an enum value that the server stores without a check, whose unknown value is read as the default of the enum
   - a list of enum values that the server stores without a check, whose unknown entries are skipped, the empty entry `[""]` of PHP included
   - a text or a switch of a webhook configuration in the form in which another program saved it, such as a number
   - a text or a list of texts from the keys of a PHP array, which turns a key of digits into a number

   The generator puts them on the properties that need them.
   They are public with the `AzuraCast` prefix, because the context of an application that lists a model must reach them ([serialise the models yourself](../300-guides/publish-with-native-aot.md#serialise-the-models-yourself)).

## Native AOT and trimming

1. **The members of `System.Type` count as reflection,** such as `Type.IsAssignableFrom` and `Type.Name`, although they are safe to trim, so nobody has to judge each one.
   One exception to the general rule [Add no reflection](120-csharp-json-aot-and-analysers.md#native-aot-and-trimming) stays: the type name of an exception (`exception.GetType()` with `FullName` or `Name`), as the tag `error.type` of a [span and a measurement](../400-reference/115-telemetry.md#tags) and in the log event of a failed upload progress.
   Only the type itself knows its name, and trimming keeps it.
2. **A regular expression is a partial property and not a partial method** (MA0190), so every one is declared alike.
3. **The console output of a diagnosis that nobody parses is no invariant data,** such as the output of the AOT check, so it needs no invariant culture.
4. **The publish that the [general rule](120-csharp-json-aot-and-analysers.md#native-aot-and-trimming) asks for is the AOT check, on every target framework, and a change of the HTTP core needs it too.**
   It publishes [tests/AzuraCast.NET.AotCheck/](../../tests/AzuraCast.NET.AotCheck/) with Native AOT and fails on every IL2xxx and IL3xxx warning ([the AOT check](../500-operations/005-ci.md#the-aot-check)).

## Analysers and warnings

1. **Every project gets these packages** as `GlobalPackageReference` entries of [Directory.Packages.props](../../Directory.Packages.props), next to the analysers of the .NET SDK.
   Only the two projects of the RUL analysers get none of them:

   | Package | Rules | What it reports |
   |---|---|---|
   | The .NET SDK analysers | CA, IDE | Correctness, design and code style |
   | `Meziantou.Analyzer` | MA | Correctness, performance and API design. `MeziantouAnalysisMode` is `all-warnings`, so every rule is a warning unless the `.editorconfig` turns it off |
   | `Microsoft.CodeAnalysis.BannedApiAnalyzers` | RS0030 | The [banned symbols](#the-banned-symbols) |
   | `Roslynator.Analyzers`, `Roslynator.CodeAnalysis.Analyzers`, `Roslynator.Formatting.Analyzers` | RCS | Style, simplification and formatting |
   | `Roslynator.CodeFixes`, `Roslynator.Refactorings` | none | Code fixes and refactorings in the editor, and nothing in the build |
   | `SonarAnalyzer.CSharp` | S | Bugs and code smells |
   | [CodeRules.Analyzers](../../src/CodeRules.Analyzers/) | RUL | The [rules of the RUL analysers](240-rul-analysers.md) that no package checks. [Shared.Build.targets](../../Shared.Build.targets) gives it to every project, as an analyser that never enters the package of the library |

2. **No package analyses [src/CodeRules.Analyzers/](../../src/CodeRules.Analyzers/) and its tests,** because their own `Directory.Build.props` takes only [Shared.Build.props](../../Shared.Build.props) from the root folder and turns the analysers off.
   [SelfCheckTests.cs](../../tests/CodeRules.Analyzers.Tests/SelfCheckTests.cs) runs the RUL rules over the sources of both.
3. **These rules are off because they contradict a convention,** and the [.editorconfig](../../.editorconfig) gives the reason for each other one:

   | Rule | Why it is off |
   |---|---|
   | MA0004 | It reports the same call as CA2007 |
   | MA0007 | The style leaves out the comma after the last value (RCS1260) |
   | MA0157 | It contradicts MA0156 |
   | MA0175 | A record is written `sealed record class` |
   | MA0177 | A summary is written over several lines (RCS1253, MA0211) |
   | MA0214, MA0215, RCS1174 | [RUL0012](240-rul-analysers.md#rul0012-a-returned-task) decides when a method may return a task: MA0214 reports the same without the exception for an argument check, and the other two contradict it |

4. **Of [two packages that report the same thing](120-csharp-json-aot-and-analysers.md#analysers-and-warnings), the one that is not the reference for the subject loses its rule,** for example CA1829 (MA0020) and S2933 (IDE0044).
5. **These rules carry conventions, so they stay on:** RCS1126, RCS1248, MA0148 and MA0149 as errors, RCS1198 and RCS1243 as warnings, and CS1591, MA0048, MA0051 and MA0026.
6. **IDE0005 reports an unused `using` directive in every project,** because every project writes its XML documentation file, without which the compiler does not report one.
   CS1591 and RCS1140 are off in `tests/` and `tools/`, whose documentation nobody publishes.
7. **A call that the telemetry wraps passes its task on instead of awaiting it,** so that the telemetry allocates nothing of its own.
   This is an exception from the rule for [waiting for a task](250-csharp-async.md#waiting-for-a-task), which RUL0012 reports.
   It covers the `static (state, token)` lambdas that [AzuraCastClientContext.cs](../../src/AzuraCast.NET/AzuraCastClientContext.cs) and [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/Public/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs) give to `MeasureAsync`, which awaits the task, and `OpenAsync` of the watcher without a listener.

## The banned symbols

1. **[BannedSymbols.txt](../../BannedSymbols.txt) binds every project that is not a test project, and [BannedSymbols.Aot.txt](../../BannedSymbols.Aot.txt) only one that sets `IsAotCompatible` or `PublishAot`** ([the two lists](120-csharp-json-aot-and-analysers.md#analysers-and-warnings)).
   Here the first one also binds the model generator, the recorder and `AzuraCast.NET.TestSupport`, and both bind the library, the samples and [tests/AzuraCast.NET.AotCheck/](../../tests/AzuraCast.NET.AotCheck/).
2. **A web sample maps an endpoint with the `RequestDelegate` overload, which takes the `HttpContext`.**
   A handler that binds parameters needs reflection or the request delegate generator, and the code of that generator uses LINQ, which is banned ([receive webhooks](../300-guides/receive-webhooks.md#run-the-sample)).
   So its endpoint sets the status code itself and returns no `TypedResults` and no problem details ([answers](290-csharp-web.md#answers)), because a `RequestDelegate` returns no value.
   The webhook sample also has no sign-in and no fallback policy ([who may call](290-csharp-web.md#who-may-call)), because AzuraCast signs nothing, so a secret in the path guards the endpoint.
3. **A new entry names its symbol by its documentation ID** (`T:` for a type, `M:` for a method, `P:` for a property, `F:` for a field), because the analyser reads that form.

## Files that a build writes

Next to what [reproducible builds](120-csharp-json-aot-and-analysers.md#reproducible-builds) ask for, [Shared.Build.props](../../Shared.Build.props) and [Shared.Build.targets](../../Shared.Build.targets) set these for every project:

1. **Only a project that is packed keeps its XML documentation in the output folder,** because the others write the file only for the checks of the compiler, and a published folder holds none.
   It is not copied with a reference either, so the [library tests](../../tests/AzuraCast.NET.Tests/AzuraCast.NET.Tests.csproj), which read it, copy it themselves.
2. **A Native AOT program for Windows loads the libraries of its import table only from the system folder,** so a planted library beside it is not loaded, and it names its `.pdb` file without a path.
3. **A restore warns about an SDK that has a known vulnerability or gets no more releases** (NETSDK1238 to NETSDK1240).

## Generated code

1. **The [.editorconfig](../../.editorconfig) sets `generated_code = false` for the files of our generators,** because they are [analysed like code written by hand](120-csharp-json-aot-and-analysers.md#analysers-and-warnings).
   That covers the `*.g.cs` files of the [model generator](../200-development/135-model-generator.md) in [src/](../../src/) and [tests/](../../tests/), and the `AzuraCastVersion.g.cs` that the target `WriteAzuraCastVersion` writes into `artifacts/obj/`.
   The output of source generators, such as the JSON context, and the files of the SDK (`AssemblyInfo`, `GlobalUsings`) stay `generated_code = true`.
2. **Where the shape of the API or of the output contradicts a rule, the generator writes a `[SuppressMessage]` with its justification and its date:**

   | Rule | Where |
   |---|---|
   | CA1008 | An enum of the numbers of the API without a zero |
   | CA1056 | An address that the API gives as a string |
   | CA1506 | The contract table `SchemaTypes` of the library tests, which names every generated record |
   | CA1711 | A schema name with a reserved suffix |
   | CA1720 | The name `guid` |
   | CA1815 | A union, whose struct the compiler writes |

   It also writes a `#pragma warning disable CA1716` around the namespace line of the area `Public`.

## Runtime Async

[Runtime Async](120-csharp-json-aot-and-analysers.md#runtime-async) changes the net11.0 build only, and one package ships both frameworks, because their public APIs are alike.

1. **[Shared.Build.targets](../../Shared.Build.targets) sets the switch and not a props file,** because a project with one framework sets `TargetFramework` after `Directory.Build.props` was read.
2. **Only a compiler of the .NET 11 SDK accepts the switch,** which the pin in [global.json](../../global.json) guarantees.
3. **[RuntimeAsyncTests.cs](../../tests/AzuraCast.NET.Tests/RuntimeAsyncTests.cs) proves it on both frameworks.**
