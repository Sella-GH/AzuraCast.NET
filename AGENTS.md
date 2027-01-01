# AzuraCast.NET

AzuraCast.NET is an AOT-compatible, trimmable .NET client for the web radio API of [AzuraCast](https://github.com/AzuraCast/AzuraCast), packed as a NuGet package for net10.0 and net11.0.
Besides the library in [src/AzuraCast.NET/](src/AzuraCast.NET/) the repository holds the net11.0 samples in [samples/](samples/), the analysers in [src/CodeRules.Analyzers/](src/CodeRules.Analyzers/) and the [model generator](tools/AzuraCast.NET.ModelGenerator/), the last two with tests in [tests/](tests/).
The [issues](https://github.com/Sella-GH/AzuraCast.NET/issues) list the work that is still open; check them before larger changes.

## Source of truth

This is the guide for contributors and coding agents, and [CLAUDE.md](CLAUDE.md) and [.github/copilot-instructions.md](.github/copilot-instructions.md) only lead here.
When the code and a document disagree, trust the code and correct the document that owns the fact, and this file where it repeats it.

## Quick reference

Run every command from the root of the repository.

- Before a push: the quick checks of what you changed, such as the documents, the scripts and single tests, are enough, because GitHub runs the full check for every pull request ([where the check runs](docs/500-operations/005-ci.md)).
- The full check on your machine, which is optional: `pwsh scripts/Invoke-LocalCheck.ps1`, with `-Push` to push when it passes ([what it runs](docs/500-operations/005-ci.md#the-local-check)).
- After the pull request opens: `gh pr checks <number> --watch` waits for the two checks that `main` requires ([the gate of main](docs/500-operations/005-ci.md#the-gate-of-main)).
- Once in each clone: `git config core.hooksPath .githooks`
- Restore and build: `dotnet build AzuraCast.NET.slnx -c Release`, and `-c Debug` ([setup](docs/200-development/005-setup.md), [build and test](docs/200-development/025-build-and-test.md)).
- Test: `dotnet test --solution AzuraCast.NET.slnx -c Release`; the library tests replay anonymised responses of a local AzuraCast ([recording](docs/200-development/055-record-fixtures.md)).
- Check the documents: `pwsh scripts/Test-Documentation.ps1`, with `-WriteIndex` to generate the index ([rules](docs/000-handbook/030-documentation.md)).
- Lint and format the changed scripts: `pwsh scripts/Test-PowerShell.ps1 -Fix`, with `-All` for every one ([check](docs/500-operations/020-powershell-check.md)); their Pester tests are in [tests/scripts/](tests/scripts/).
- Get a ready environment: the [dev container](docs/200-development/015-dev-container.md) on every system, or on Windows a WSL distribution with a local AzuraCast from `pwsh scripts/New-ContributorBox.ps1` ([contributor box](docs/200-development/105-contributor-box.md)).
- Pack: `dotnet pack AzuraCast.NET.slnx -c Release`; only the library packs, into `artifacts/package/release/`.
- Run the console sample: `dotnet run --project samples/AzuraCast.NET.Samples.Console -c Release`, with `AzuraCast:BaseAddress` and `AzuraCast:ApiKey` in user secrets, never committed ([guide](docs/200-development/035-run-the-sample.md)).
- Update the OpenAPI snapshot: `pwsh scripts/Update-OpenApiSnapshot.ps1 -DryRun`, then without `-DryRun` ([runbook](docs/500-operations/095-update-the-openapi-snapshot.md)).
- Regenerate the models: `dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release`; never edit a `*.g.cs` file ([guide](docs/200-development/135-model-generator.md)).
- Build the documentation site: `pwsh scripts/Invoke-LocalCheck.ps1 -Part site` ([guide](docs/200-development/010-documentation-site.md)).

## Hard rules

Each line sums up a rule that no check enforces, and the linked page owns its reason and detail.

- No new reflection, not even a member of `System.Type`, and every serialised type goes into a source-generated JSON context ([JSON](docs/000-handbook/120-csharp-json-aot-and-analysers.md#json-and-serialisation), [AOT](docs/000-handbook/125-json-and-build-rules.md#native-aot-and-trimming)).
- Within one AzuraCast version nothing breaks, and the pack does not see a changed default value, a changed nullability or a new `required` ([compatibility](docs/000-handbook/135-library-api.md#compatibility)).
- Every public type of the library has the prefix `AzuraCast` ([names](docs/000-handbook/075-library-layout.md#names)).
- Endpoint paths come from the generated request descriptions, never from a literal in a client ([constants](docs/000-handbook/115-coding-rules-and-analysers.md#constants)).
- No secret, API key, real host name or personal data in code, tests, logs or documents, except in `Trace` records while `LogSensitiveData` is on ([security](docs/000-handbook/080-security.md#secrets-and-identifiers), [the API key](docs/000-handbook/085-api-key-and-logs.md#the-api-key)).
- Nothing is reported to the AzuraCast project ([the AzuraCast project](docs/000-handbook/015-gate-and-upstream.md#the-azuracast-project)).
- A workflow that starts on `pull_request` gets no secret and no write permission ([workflows](docs/000-handbook/340-workflows.md#what-starts-a-workflow)).
- A change of scope needs the owner's answer, and pushes, merges and releases follow the standing permission ([scope](docs/000-handbook/010-working-rules.md#scope-and-decisions), [reviews and merges](docs/000-handbook/010-working-rules.md#reviews-and-merges)).

## Review guidelines

No check enforces these, so every reviewer, Codex included, reports a breach ([code review](docs/000-handbook/060-code-review.md#review-guidelines)).

- A file does one job ([one job per file](docs/000-handbook/070-code-layout.md#one-job-per-file)).
- A comment says only what the code cannot ([comments](docs/000-handbook/050-writing-style.md#comments)).
- A resource that must be released before the code after it gets a block of its own ([resources](docs/000-handbook/070-code-layout.md#resources)).
- No code rebuilds what the framework, a package in use or this repository already offers ([framework first](docs/000-handbook/010-working-rules.md#framework-first)).
- A test finds a mistake that no other test finds ([only the tests that are needed](docs/000-handbook/070-code-layout.md#only-the-tests-that-are-needed)).
- In the test projects and the analysers, which the banned-symbol list does not bind, a point in time is a `DateTimeOffset` and the current time comes from a `TimeProvider` ([points in time](docs/000-handbook/115-coding-rules-and-analysers.md#points-in-time)).
- A script test names each file of [scripts/](scripts/) that it uses in a form the [test graph](docs/500-operations/090-choice-of-the-script-tests.md#the-test-graph) reads.

## Documentation map

The [documentation index](docs/README.md) lists every document, and the [handbook overview](docs/000-handbook/000-overview.md) says which page to read for which task.
The [repository map](docs/000-handbook/005-repository-map.md) says what each folder holds, with the tasks and facts of this project.

Trust this guide for the conventions of the whole repository.
Search further when a task needs a detail of the implementation, an instruction looks out of date, or an error is not described.

## Agent skills

The [skills index](.agents/skills/README.md) lists the skills of this repository and what each one does.
