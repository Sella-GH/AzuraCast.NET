---
title: Code map of the generator, tests and scripts
type: reference
summary: Where to look first for the generated models, the OpenAPI snapshot and patches, the generator, the tests and the scripts.
audience: [agent, human]
covers: [tools/AzuraCast.NET.ModelGenerator/**, openapi/**, tests/**, scripts/**, .github/workflows/**, .devcontainer/**]
last_reviewed: 2026-12-25
status: current
---

# Code map of the generator, tests and scripts

This page continues the [code map](005-code-map.md) of the library with the files that produce, test and check it; it lists locations only.

## Generated models

Every `*.g.cs` file under [src/AzuraCast.NET/](../../src/AzuraCast.NET/) is written by the generator and never edited ([model generator guide](../200-development/135-model-generator.md)).
They are the records, enums and unions beside their area, for example [AzuraCastStation.g.cs](../../src/AzuraCast.NET/AzuraCastStation.g.cs).
The others are the operations files of the [code map of the areas](025-code-map-areas.md), the [AzuraCastParameterNames.g.cs](../../src/AzuraCast.NET/Operations/AzuraCastParameterNames.g.cs) and the [AzuraCastJsonContext.g.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.g.cs).
Hand-written files beside them are the interfaces, the implementations and the types named in that page and in the [code map](005-code-map.md).

## OpenAPI snapshot and patches

| File | What it is |
|---|---|
| [openapi/openapi.yml](../../openapi/openapi.yml) | The committed snapshot of the AzuraCast API document |
| [openapi/upstream-commit.txt](../../openapi/upstream-commit.txt) | The commit of the AzuraCast release tag the snapshot comes from |
| [openapi/patches.yml](../../openapi/patches.yml) | An OpenAPI Overlay that fixes defects of the upstream document |
| [openapi/uncovered-operations.txt](../../openapi/uncovered-operations.txt) | Operations without a client method; empty |
| [scripts/Update-OpenApiSnapshot.ps1](../../scripts/Update-OpenApiSnapshot.ps1) | Downloads the document of the newest stable release and opens or updates the pull request, with its jobs in the `OpenApi*.psm1` modules beside it; run by the workflow [openapi-snapshot.yml](../../.github/workflows/openapi-snapshot.yml) ([the snapshot](../500-operations/105-openapi-snapshot.md)) |

## Generator

[tools/AzuraCast.NET.ModelGenerator/](../../tools/AzuraCast.NET.ModelGenerator/) reads the snapshot and the patches and writes the generated files:

| File | What it does |
|---|---|
| [Program.cs](../../tools/AzuraCast.NET.ModelGenerator/Program.cs), [GeneratorPipeline.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratorPipeline.cs), [OpenApiDocumentLoader.cs](../../tools/AzuraCast.NET.ModelGenerator/OpenApiDocumentLoader.cs) | The entry point, the stages and the loading of the patched document |
| `*Builder.cs`, [SchemaFlattener.cs](../../tools/AzuraCast.NET.ModelGenerator/SchemaFlattener.cs), [TypeResolver.cs](../../tools/AzuraCast.NET.ModelGenerator/TypeResolver.cs), [ModelRegistry.cs](../../tools/AzuraCast.NET.ModelGenerator/ModelRegistry.cs) | Turn schemas into records, enums and unions |
| `*Emitter.cs` | Write the records, enums, unions, request descriptions, parameter names, JSON context and the contract map of the tests |
| [OperationDescriber.cs](../../tools/AzuraCast.NET.ModelGenerator/OperationDescriber.cs), [AreaPlanner.cs](../../tools/AzuraCast.NET.ModelGenerator/AreaPlanner.cs), [FolderOverride.cs](../../tools/AzuraCast.NET.ModelGenerator/FolderOverride.cs), [FileLayout.cs](../../tools/AzuraCast.NET.ModelGenerator/FileLayout.cs), [PagedOperations.cs](../../tools/AzuraCast.NET.ModelGenerator/PagedOperations.cs) | Describe the operations and decide which folder and file each type and description belongs to |
| [NameConverter.cs](../../tools/AzuraCast.NET.ModelGenerator/NameConverter.cs), [XmlDocText.cs](../../tools/AzuraCast.NET.ModelGenerator/XmlDocText.cs) | Turn names of the document into C# names and its text into XML documentation |
| [GeneratorRules.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratorRules.cs) | The listed rules: every table that decides something the document does not say |
| [EnumTexts.cs](../../tools/AzuraCast.NET.ModelGenerator/EnumTexts.cs) | The summaries of the enums and their members, which the document does not give |
| [ExampleHosts.cs](../../tools/AzuraCast.NET.ModelGenerator/ExampleHosts.cs) | Replaces the real host name of every URL and every e-mail address in a sample value of the document with `example.com` |
| [GeneratedSuppressions.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratedSuppressions.cs) | The suppression attributes of the generated types and members, each with its reason |
| [SecretProperties.cs](../../tools/AzuraCast.NET.ModelGenerator/SecretProperties.cs) | The properties that the text of a record leaves out, and those that only look like a secret, each with its reason ([how a new property is decided](../200-development/135-model-generator.md#how-a-new-property-is-decided)) |
| [SchemaPosition.cs](../../tools/AzuraCast.NET.ModelGenerator/SchemaPosition.cs) | Where a schema stands in the model, which decides how its type is resolved |
| [OutputWriter.cs](../../tools/AzuraCast.NET.ModelGenerator/OutputWriter.cs), [SourceWriter.cs](../../tools/AzuraCast.NET.ModelGenerator/SourceWriter.cs), [GeneratorReport.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratorReport.cs) | Write the files, delete the ones no longer produced and report what the generator decided by a listed rule |

How to run it and add a patch or a rule is in the [model generator guide](../200-development/135-model-generator.md).

## Tests

| Project | What it holds |
|---|---|
| [tests/AzuraCast.NET.Tests/](../../tests/AzuraCast.NET.Tests/) | The library tests on net10.0 and net11.0: one folder per area (`Account`, `Admin`, `PublicApi`, `Stations`), the core (`Http`, `Errors`, `Logging`, `Serialization`, `Telemetry`, `Root` for registration, options, connections, station references, pages and list queries), the recorded fixtures in `Fixtures/` and the contract tests |
| [tests/AzuraCast.NET.Tests/Contract/](../../tests/AzuraCast.NET.Tests/Contract/) | The contract tests against the patched document: [OperationCoverageTests.cs](../../tests/AzuraCast.NET.Tests/Contract/OperationCoverageTests.cs) (every operation has a marked method, a paged one a second for its page), [RequestDescriptionTests.cs](../../tests/AzuraCast.NET.Tests/Contract/RequestDescriptionTests.cs) (every description says what the document says, and every integer path parameter refuses an ID of zero or less), [PathArgumentTests.cs](../../tests/AzuraCast.NET.Tests/Contract/PathArgumentTests.cs) (every `long` ID of a client method refuses zero and a negative value, and every text argument that a method refuses is refused, before a resolver that always throws runs, every required text or file that is missing or empty is refused, and every method sends its request without its query or its position), [ModelContractTests.cs](../../tests/AzuraCast.NET.Tests/Contract/ModelContractTests.cs) (models read and write what their schema describes, for every key of the generated table [SchemaTypes.g.cs](../../tests/AzuraCast.NET.Tests/Contract/SchemaTypes.g.cs)), [ExampleTests.cs](../../tests/AzuraCast.NET.Tests/Contract/ExampleTests.cs) and [PatchedDocumentTests.cs](../../tests/AzuraCast.NET.Tests/Contract/PatchedDocumentTests.cs) (the examples and the patched document), [DocumentationContractTests.cs](../../tests/AzuraCast.NET.Tests/Contract/DocumentationContractTests.cs) (the XML documentation file of the library: one-sentence summaries and the form of every client method, the exception for an ID included, checked by [DocumentationRules.cs](../../tests/AzuraCast.NET.Tests/Contract/DocumentationRules.cs)), with their helpers |
| [tests/AzuraCast.NET.TestSupport/](../../tests/AzuraCast.NET.TestSupport/) | The shared test library: the recorded-response handler, the fixture store, the response anonymiser and the loopback server |
| [tests/AzuraCast.NET.Recorder/](../../tests/AzuraCast.NET.Recorder/) | Records the operations of [operations.json](../../tests/AzuraCast.NET.Recorder/operations.json) from a local AzuraCast into fixtures, and sends the setup operations of [seed.json](../../tests/AzuraCast.NET.Recorder/seed.json) that populate it, and anonymises the raw webhook bodies of `--payloads`, together with [scripts/Add-AzuraCastHistory.ps1](../../scripts/Add-AzuraCastHistory.ps1) and [scripts/Save-AzuraCastWebhookPayloads.ps1](../../scripts/Save-AzuraCastWebhookPayloads.ps1) with their modules beside them ([record fixtures](../200-development/055-record-fixtures.md)) |
| [tests/AzuraCast.NET.Recorder.Tests/](../../tests/AzuraCast.NET.Recorder.Tests/) | Tests of the recorder against the loopback server of the shared test library |
| [tests/AzuraCast.NET.ModelGenerator.Tests/](../../tests/AzuraCast.NET.ModelGenerator.Tests/) | Tests of each generator rule on a small document and of the output on the patched document, and [CommittedModelsTests.cs](../../tests/AzuraCast.NET.ModelGenerator.Tests/CommittedModelsTests.cs), which compares every committed `*.g.cs` file with the generator output |
| [tests/CodeRules.Analyzers.Tests/](../../tests/CodeRules.Analyzers.Tests/) | Tests of the RUL analysers, and [SelfCheckTests.cs](../../tests/CodeRules.Analyzers.Tests/SelfCheckTests.cs), which runs every rule over the sources of the analysers and of these tests |
| [tests/Documentation.Tests/](../../tests/Documentation.Tests/) | Compiles every `csharp` block of the guides and of the package readme in memory, on net10.0 and net11.0; the placeholder table is in [Placeholders.cs](../../tests/Documentation.Tests/Placeholders.cs) |
| [tests/CodeRules.GuideBlocks/](../../tests/CodeRules.GuideBlocks/), [tests/CodeRules.GuideBlocks.Tests/](../../tests/CodeRules.GuideBlocks.Tests/) | Finds the blocks of a Markdown file and compiles each one, without knowing the library, and the tests of that ([the tests of the C# blocks](../500-operations/180-documentation-site.md#the-tests-of-the-c-blocks)) |
| [tests/AzuraCast.NET.AotCheck/](../../tests/AzuraCast.NET.AotCheck/) | A native AOT consumer whose publish reports every trimming and AOT warning ([the AOT check](../500-operations/005-ci.md#the-aot-check)) |
| [tests/scripts/](../../tests/scripts/), [tests/githooks/](../../tests/githooks/) | The Pester tests of the scripts and the tests of the hooks |

The helpers that these projects share are in the [code map of the test helpers](035-code-map-test-helpers.md).

## Scripts and automation

The local check and its tooling are in [scripts/](../../scripts/); [the local check](../500-operations/030-local-check.md) describes the general modules and [CI and the local check](../500-operations/005-ci.md#the-local-check) those of this repository.

| File | What it does |
|---|---|
| [Invoke-LocalCheck.ps1](../../scripts/Invoke-LocalCheck.ps1) | Runs the checks of the repository in the parts that a change needs: documents, scripts, builds with tests, AOT check and package check, the documentation site and, on request, the coverage and CodeQL, then pushes on request |
| [LocalCheckProject.psm1](../../scripts/LocalCheckProject.psm1) | The parts, path rules, steps, workflow triggers and publishing workflows that this repository adds to the local check |
| [Select-LocalCheckJobPart.ps1](../../scripts/Select-LocalCheckJobPart.ps1) | Chooses the parts of the local check that one job of the pull request workflow runs ([the jobs](../500-operations/005-ci.md#the-jobs-of-a-pull-request)) |
| [Test-Conventions.ps1](../../scripts/Test-Conventions.ps1), [Test-PowerShell.ps1](../../scripts/Test-PowerShell.ps1), [Test-Release.ps1](../../scripts/Test-Release.ps1), [ReleaseBranch.psm1](../../scripts/ReleaseBranch.psm1) | The conventions check of added lines, the PowerShell lint, and the check that the commit can be released, with the newest release branch that publishes the site |
| [New-ContributorBox.ps1](../../scripts/New-ContributorBox.ps1), [ContributorBox.psm1](../../scripts/ContributorBox.psm1), [contributor-box/](../../scripts/contributor-box/) | Makes a WSL distribution for a contributor, with the shell scripts that provision it and that also provision a bare Ubuntu 26.04 machine ([contributor box](../200-development/105-contributor-box.md)) |
| [.devcontainer/](../../.devcontainer/) | The dev container with the tools of the setup, installed with scripts of the contributor box ([dev container](../200-development/015-dev-container.md)) |
| [.githooks/](../../.githooks/), [.claude/hooks/](../../.claude/hooks/) | The two Git hooks and the hook of the coding agent ([the hooks](../500-operations/050-hooks.md)) |
| [Invoke-ScriptTest.ps1](../../scripts/Invoke-ScriptTest.ps1) | Runs the Pester tests of the scripts, each test file in a process of its own ([a run by hand](../500-operations/080-script-tests-on-linux.md#a-run-by-hand)) |
| [Test-CommitMessage.ps1](../../scripts/Test-CommitMessage.ps1) | What the [commit-msg hook](../500-operations/050-hooks.md#the-commit-msg-hook) checks before a commit is made |
| [Test-BritishSpelling.ps1](../../scripts/Test-BritishSpelling.ps1) | The [spelling check](../500-operations/010-text-checks.md#the-spelling-check) of the changed files |
| [Find-UntypedIssue.ps1](../../scripts/Find-UntypedIssue.ps1) | Lists the open and the lately closed issues without an issue type ([issues and labels](../000-handbook/020-issues-and-labels.md)) |
| [tool-pins.json](../../scripts/tool-pins.json), [tool-pins-project.json](../../scripts/tool-pins-project.json) | The pinned versions and hashes of the downloaded tools, the general ones and those of this repository |
| [PinnedModule.psm1](../../scripts/PinnedModule.psm1) | The install of PSScriptAnalyzer and Pester for the [PowerShell check](../500-operations/020-powershell-check.md), in the pinned versions |
| [Update-ToolPin.ps1](../../scripts/Update-ToolPin.ps1), [ToolPin.psm1](../../scripts/ToolPin.psm1) | Lists the pins that are out of date and moves a pin to a release, with every archive checked ([runbook](../500-operations/035-review-a-dependency-bump.md#move-a-pin-of-a-tool)) |
| Every other `scripts/*.psm1` | The modules of the local check, the conventions check, the process, Git and GitHub helpers and the OpenAPI snapshot update, described in [the checks of the texts](../500-operations/010-text-checks.md), [the PowerShell check](../500-operations/020-powershell-check.md), [the local check](../500-operations/030-local-check.md), [the shared .NET steps](../500-operations/040-dotnet-local-check.md), [the hooks](../500-operations/050-hooks.md), [CodeQL](../500-operations/060-codeql.md), [the script tests on Linux](../500-operations/080-script-tests-on-linux.md), [the choice of the script tests](../500-operations/090-choice-of-the-script-tests.md), [CI and the local check](../500-operations/005-ci.md#the-local-check), [the shared helpers](../500-operations/045-local-check-tooling.md#the-shared-helpers) and [the OpenAPI snapshot](../500-operations/105-openapi-snapshot.md) |
| [.github/workflows/](../../.github/workflows/) | The workflows: the two checks of a pull request, the CI after a merge, CodeQL, the OpenAPI snapshot, the backports, the site and the release, with the events that start each ([Workflows and Dependabot](../500-operations/015-workflows-and-dependabot.md#workflows)) |
| [Test-Documentation.ps1](../../scripts/Test-Documentation.ps1), [DocsCheck.psm1](../../scripts/DocsCheck.psm1) | The documentation check: the command line and the report, with a `DocsCheck<name>.psm1` module each for the files, the Markdown, the finding and every group of rules |
| [Test-Attribution.ps1](../../scripts/Test-Attribution.ps1), [AttributionCheck.psm1](../../scripts/AttributionCheck.psm1) | The attribution check of the pull request text |
| [Test-FrameworkFirst.ps1](../../scripts/Test-FrameworkFirst.ps1), [FrameworkFirstCheck.psm1](../../scripts/FrameworkFirstCheck.psm1) | The framework-first check of the pull request text |
| [Test-DocumentationCoverage.ps1](../../scripts/Test-DocumentationCoverage.ps1), [DocsCoverageCheck.psm1](../../scripts/DocsCoverageCheck.psm1) | The check that a pull request reviews every document whose `covers` name a changed file |
| [checks.json](../../scripts/checks.json), [CheckConfiguration.psm1](../../scripts/CheckConfiguration.psm1) | What the text checks do differently in this repository, and the code that reads it ([the configuration](../500-operations/010-text-checks.md#the-configuration)) |
| [Test-TitleLength.ps1](../../scripts/Test-TitleLength.ps1), [TitleLengthCheck.psm1](../../scripts/TitleLengthCheck.psm1) | The title length check of the pull request text |
| [PullRequestCheck.psm1](../../scripts/PullRequestCheck.psm1), [MarkdownProse.psm1](../../scripts/MarkdownProse.psm1), [PathGlob.psm1](../../scripts/PathGlob.psm1) | The code that the checks of the pull request text share: the command line, the exemption, the commits and the report, the lines of a text outside fenced code, which the documentation check reads too, and the globs |
