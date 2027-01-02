---
title: Documentation index
type: index
summary: Every document under docs/, by folder, with its summary.
audience: [agent, human]
last_reviewed: 2026-12-23
status: current
---

# Documentation index

Read [AGENTS.md](../AGENTS.md) first: it holds the commands, the hard rules and the review guidelines.
The [handbook overview](000-handbook/000-overview.md) says which page to read for which task.

The samples in [samples/](../samples/) are code and no documents, and each one is run from its page: the [console sample](200-development/035-run-the-sample.md), the [webhook receiver](300-guides/receive-webhooks.md#run-the-sample) and the [watcher of the live feed](300-guides/watch-now-playing.md#run-the-sample).
Open work is tracked in the [issues](https://github.com/Sella-GH/AzuraCast.NET/issues).

The index is generated from the front matter of the documents with `pwsh scripts/Test-Documentation.ps1 -WriteIndex`.
Change the title or the summary in the document and never here ([the index](000-handbook/030-documentation.md#the-index)).

<!-- docs-index:start -->
## Handbook

| Document | Summary |
|---|---|
| [Handbook overview](000-handbook/000-overview.md) | Which page of the handbook to read for which task, which document owns which kind of fact, and how the pages are numbered. |
| [Repository map](000-handbook/005-repository-map.md) | What each folder of the repository holds, what to read for the tasks that only this project has, and which file or document owns each fact of the project. |
| [Working rules](000-handbook/010-working-rules.md) | Scope, the gate, pushes and merges, follow-ups, owner's rules, the running program, framework first, shared code, dependencies and releases. |
| [The gate and AzuraCast upstream](000-handbook/015-gate-and-upstream.md) | What gates main and what the local check runs here, how workflows start, where package versions stand, what framework first searches, and how to deal with the AzuraCast project. |
| [Issues and labels](000-handbook/020-issues-and-labels.md) | The six issue types, the four general area labels, and the GitHub relationships that link related issues, with their commands. |
| [Area labels](000-handbook/025-area-labels.md) | The labels for the parts of this product and who applies them, next to the four general area labels. |
| [Documentation standard](000-handbook/030-documentation.md) | Where each kind of document lives, the document types, the front matter and writing rules, the size limits, the entry points and the documentation pass after every change. |
| [Commits and pull requests](000-handbook/040-commits-and-prs.md) | How commit subjects and pull requests are written, which changes get a report with screenshots or numbers, how pull requests merge, and why no text names a coding assistant. |
| [Writing style and comments](000-handbook/050-writing-style.md) | British English, no em or en dashes, no semicolons in user texts and comments, directions and versions, the capitals of interface text, the spellings an identifier keeps, and when to comment. |
| [XML documentation of the library](000-handbook/055-xml-documentation.md) | The texts copied from the API document, examples, remarks and links to the guides, and the one form with standard texts in which every client method is documented. |
| [Code review](000-handbook/060-code-review.md) | The baseline that every pull request is checked against, the five review guidelines that always apply, the automatic review loop, how to wait for a person, and how a finding is reported. |
| [Review of the library](000-handbook/065-review-of-the-library.md) | What a review of this repository checks besides the general baseline - the AzuraCast API, the public API, Native AOT, serialisation and the reference site - and who asks for the automatic review. |
| [Code layout](000-handbook/070-code-layout.md) | What one file holds and that it does one job, how folders and files are named, where tests and shared helpers live, how many tests a behaviour has, and how a resource is released. |
| [Layout of the library](000-handbook/075-library-layout.md) | The prefix of the public types, the area folders of the library and what goes into each, the root namespace, and how the samples are laid out. |
| [Security](000-handbook/080-security.md) | Secrets, logs, connections and encryption, how outside input is treated, which permissions a token gets, what telemetry and personal data need, and how a vulnerability is reported. |
| [The API key and the logs](000-handbook/085-api-key-and-logs.md) | How the library sends the API key, which addresses it connects to, what its log records, spans and exceptions may hold, the one exception for Trace records, and the anonymised fixtures. |
| [Community files](000-handbook/090-community-files.md) | Which community files a public repository keeps, who reads each, what each holds, and the rules of the readme, the issue forms, the security policy and the credits. |
| [Community files of the project](000-handbook/095-community-files-of-the-project.md) | What the readmes, the guides, the issue forms, the code of conduct, the security policy and the credits of this repository hold, and the exceptions to the general rules. |
| [C# language features](000-handbook/100-csharp-language.md) | The C# language version, the language features the code uses and where, collection arguments, labelled jumps, closed hierarchies and unions, and the form of records and structs. |
| [Language features in this repository](000-handbook/105-language-features.md) | Where this repository goes further than the C# language rules or departs from them - polyfills, extension methods, the unions of the models, record bases and one mutable struct. |
| [C# coding rules](000-handbook/110-csharp-coding.md) | Types and names, one type per file, braces, patterns, collections, expressions, texts, events, comments, constants, points in time, files, argument validation, logging and tests. |
| [Coding rules of the library](000-handbook/115-coding-rules-and-analysers.md) | The C# coding rules that come from the library itself - what a client returns, where endpoint paths and query keys come from, which clock the library reads, and how the log events are kept. |
| [C# rules for JSON, Native AOT and analysers](000-handbook/120-csharp-json-aot-and-analysers.md) | Source-generated JSON, Native AOT and trimming, invariant formatting, analysers and warnings, suppressions, banned symbols, reproducible builds, targets of our own and Runtime Async. |
| [JSON and build rules of this repository](000-handbook/125-json-and-build-rules.md) | The JSON contexts and generated models, the converters, Native AOT checks, the analyser packages and the rules that are off, the banned symbols, generated code and Runtime Async. |
| [C# rules for published libraries](000-handbook/130-csharp-libraries.md) | Target frameworks, the public API and what breaks it, folders and namespaces, full XML documentation, the package, and symbols that link to the source in a library that others install. |
| [The API of the library](000-handbook/135-library-api.md) | Which .NET versions the library and the samples target, which changes of the public API are allowed within one AzuraCast version, and why a second registration of a name fails. |
| [Move to a new .NET major version](000-handbook/150-dotnet-major-move.md) | How a repository moves to a new .NET major version - readiness, six phases in a fixed order, the release freeze, rules for every phase, the close-out and how to check the result. |
| [Move the library to a new .NET major version](000-handbook/155-dotnet-major-move-of-the-library.md) | What each phase of a move to a new .NET major version changes in this repository, which release branches stay as they are, and how to check the package afterwards. |
| [PowerShell rules](000-handbook/170-powershell.md) | The PowerShell version, the form of a script, names, parameters, help texts, modules, and the analyser and formatter with one settings file and its suppressions. |
| [Working on Windows](000-handbook/200-windows-tooling.md) | Pitfalls of a Windows workstation and their solutions - line endings, Git Bash paths, the executable bit, signed commits, texts for GitHub, containers and screenshots. |
| [GitHub Actions](000-handbook/230-github-actions.md) | Pitfalls of GitHub Actions and the gh command line and their solutions - what starts a run, files and artifacts, steps, Dependabot, stacks, releases and the cost of a job. |
| [The RUL analysers for C#](000-handbook/240-rul-analysers.md) | What each of the analysers RUL0001 to RUL0029 in src/CodeRules.Analyzers reports and skips, how a project gets them, and how one is switched off. |
| [Asynchronous C# code](000-handbook/250-csharp-async.md) | What an asynchronous method returns, takes and is called, waiting, argument checks, work that nobody awaits, time limits, locks, queues, threads and parallel work in C#. |
| [Errors and resources in C#](000-handbook/260-csharp-errors.md) | What a catch names, how a cancellation is caught, when a failure is a return value, what a failed method leaves behind, exception types and messages, Dispose and unmanaged handles in C#. |
| [Tests in C#](000-handbook/270-csharp-tests.md) | Where C# tests stand and what they are named, what a test may not hold, doubles and set-up, waiting, the state of the process, the database of a test and when a test may be skipped. |
| [Services, settings and HTTP clients in C#](000-handbook/280-csharp-services.md) | How a container is checked, which lifetime a service has, how it is registered and resolved, how a host ends, how settings are read and checked, log categories, HTTP clients and retries. |
| [Web services and Entity Framework Core](000-handbook/290-csharp-web.md) | How a web service in C# protects its endpoints, reads requests, answers and changes its contract, and how Entity Framework Core is used for contexts, queries, writes, conflicts and retries. |
| [PowerShell code](000-handbook/300-powershell-code.md) | How PowerShell code handles lists, output, conditions, paths, texts, errors, native programs, web calls, generated code and speed, each rule with its reason. |
| [PowerShell tests](000-handbook/310-powershell-tests.md) | What the Pester tests of the scripts cover, how a test file is built, and the rules for its names, examples, assertions, mocks and skipped tests. |
| [PowerShell pitfalls](000-handbook/320-powershell-pitfalls.md) | Where PowerShell gives a wrong result without an error, in values, lists, hashtables, errors, programs and files, and what to write instead. |
| [Shell scripts](000-handbook/330-shell.md) | How a Bash script and a Git hook are written - the version, strict mode, failures, exit codes, tests, variables, file names, output, comments, form and the checks. |
| [Workflows](000-handbook/340-workflows.md) | Rules for GitHub Actions - what starts a workflow, names, limits and waiting, the pins, permissions and secrets, values and scripts, caches, the runner and the choice of an action. |
| [Containers](000-handbook/420-containers.md) | How a Dockerfile chooses, pins and builds its images, which user and rights a container gets, how a published image is kept up to date, and what a Compose file for users holds. |
| [Security in C#](000-handbook/460-csharp-security.md) | The types and calls with which C# code keeps the security rules - secrets in memory and in records, encryption, comparisons, named pipes, paths, sizes, enums, patterns, strict decoding and metrics. |
| [Unsafe code and native functions in C#](000-handbook/500-csharp-native-code.md) | When unsafe code is allowed, the limit for stackalloc, how long a method may use borrowed memory, and how a native function is declared and its error code read. |
| [Guides and the site](000-handbook/510-guides-and-the-site.md) | How the guides and the hand-written pages of the DocFX site differ from other documents, with their form, length, addresses, versions, links, alerts, tabs and code blocks. |
| [Guides of a library](000-handbook/520-guides-of-a-library.md) | How the guides of a .NET library link its API reference, how its readme and XML documentation link the guides, and how the C# blocks of the guides are compiled in the tests. |
| [Ready-made sources](000-handbook/540-ready-made-sources.md) | The C# classes that a project compiles in from src/SharedCode instead of writing its own, how it compiles them in and what each of them needs. |

## Architecture

| Document | Summary |
|---|---|
| [Architecture overview](100-architecture/005-overview.md) | The projects of the solution, the package and its namespace, how the code is split into area folders, what is generated and what is hand-written, and how a consumer calls the API end to end. |
| [Clients and connections](100-architecture/015-clients.md) | How the client facade, the area classes, the connection resolvers, the factory and the dependency injection registration fit together, and how an area method builds and sends one request. |
| [The request pipeline](100-architecture/025-request-pipeline.md) | How a call travels from an area method through the request builder, sender and named clients to the answer, with timeouts, redirects, transfers and error mapping. |
| [Uploads](100-architecture/035-uploads.md) | How a file of an upload reaches the server, as one streamed request or in chunks of the Flow protocol, with the retries, the time budget and the errors of each way. |
| [The live now-playing feed](100-architecture/045-live-feed.md) | How WatchAsync follows the now-playing data of stations over the server-sent event stream of Centrifugo, outside the request descriptions, with its silence limits, deduplication and reconnects. |
| [Serialisation](100-architecture/055-serialisation.md) | The two JSON contexts and the public options, how a request record writes only what was set, the converters for the quirks of the API, the enums, and the unions that both frameworks read and write. |
| [The handler chain](100-architecture/065-handler-chain.md) | The handlers that a request passes, how the key handler checks the origin, what the two resilience pipelines do and how the primary handler is set. |

## Development

| Document | Summary |
|---|---|
| [Set up the development environment](200-development/005-setup.md) | Install the .NET SDK that global.json selects and the runtime of the samples, choose an editor, and check that the solution restores. |
| [Build the documentation site](200-development/010-documentation-site.md) | Build the DocFX site from docs/site/ and the guides on this machine, and view it in a browser before a change is merged. |
| [Open the dev container](200-development/015-dev-container.md) | Open the repository in a container that holds every tool of the setup, on macOS, Linux, Windows or GitHub Codespaces, and run the local check in it. |
| [Build, pack and test](200-development/025-build-and-test.md) | Restore, build, pack and test the solution from the command line, run every check at once with the local check, measure the coverage of the library, and list what to check before a pull request. |
| [Run the sample against your own AzuraCast instance](200-development/035-run-the-sample.md) | Store the base address and API key of your instance in user secrets or environment variables, run the console sample, and turn on the Trace log of the library. |
| [Record test fixtures from a local AzuraCast](200-development/055-record-fixtures.md) | Run AzuraCast in Docker, give the recorder a key of that server, record anonymised responses into the test fixtures and review them before a commit. |
| [Which run a fixture needs](200-development/065-fixture-runs.md) | What each run of the fixture recording leaves on the local AzuraCast and for how long, what each fixture needs at the time of the call, and which runs a situation needs. |
| [Fixed IDs of the recorded fixtures](200-development/075-fixture-fixed-ids.md) | Which IDs the recorder writes as fixed values into the fixtures, how an operation gives a captured value its fixed value, and which values the tests use. |
| [Capture the webhook payloads from a local AzuraCast](200-development/085-record-webhook-payloads.md) | Cause every trigger of a generic webhook on a quiet local AzuraCast, save the raw bodies that it posts and let the recorder anonymise them into the fixtures of the payload tests. |
| [Seed a local AzuraCast for the recording](200-development/095-seed-the-server.md) | Give the local AzuraCast the data that the committed fixtures show with the seed list and the history script, and reset the server when a run left a state that a recording must not see. |
| [Make a contributor box on Windows](200-development/105-contributor-box.md) | Create a fresh Ubuntu 26.04 WSL distribution that builds, tests and records fixtures for this repository, with a local AzuraCast and test data, ready for the seed, and remove it again. |
| [Update the local AzuraCast to a new version](200-development/115-update-the-server.md) | Move the local AzuraCast of the recording to the AzuraCast version of a new OpenAPI snapshot without losing its seed and history, and check the version it runs. |
| [Capture the live feed of now playing from a local AzuraCast](200-development/125-capture-the-live-feed.md) | Play a track of 180 seconds on the local AzuraCast, read its live feed of now playing for a minute, anonymise the frames into the fixture of the feed tests and put the server back into its seed state. |
| [Run the model generator and add a patch](200-development/135-model-generator.md) | Regenerate the models, the enums and the JSON context from the OpenAPI snapshot, fix a document defect with a patch, and add a rule to the generator when a whole class of schemas needs one. |
| [Add a converter to the model generator](200-development/145-add-a-converter.md) | Know the converters for the PHP quirks of AzuraCast and the properties that the generator gives them, and add one with its generator rule when a fixture shows a new quirk. |
| [Add an endpoint](200-development/155-add-an-endpoint.md) | Cover a new AzuraCast operation with a client method, from the OpenAPI snapshot through the area interface, the fixture and the test to the coverage page. |

## Guides

| Document | Summary |
|---|---|
| [API keys](300-guides/create-and-store-an-api-key.md) | Create an API key in AzuraCast or in code, store it in user secrets, an environment variable or a source of your own, and check that it works. |
| [Call the API](300-guides/call-the-api.md) | Find a method in the client, name a station, read public and station data, control the services, build public addresses and send a value that can have two types. |
| [Connect at run time](300-guides/connect-at-run-time.md) | Make a client from a connection or a resolver, for servers and keys that you keep in a database, and set the options of such clients for the whole host or for one client. |
| [Connect to AzuraCast](300-guides/connect-to-an-installation.md) | Install the package, register an installation from configuration, the environment or code, get the client in every way, use several installations and change the HTTP client. |
| [Errors](300-guides/handle-errors.md) | Catch every failure of a call at once, by its type or by its status, tell a timeout from a cancellation, know what the library retries and log an exception safely. |
| [Health checks](300-guides/check-the-health.md) | Report from an ASP.NET Core health endpoint whether AzuraCast answers, for one or several installations, and check the API key or a station as well. |
| [Lists and filters](300-guides/lists-and-filters.md) | Read a list whole or page by page, and let the server search, sort and filter it. |
| [Logging](300-guides/log-the-calls.md) | Set the log level of the library in the configuration or in code, see what each level writes, hide the host that the retries log and turn on the sensitive data in development. |
| [Media files](300-guides/transfer-media-files.md) | Upload media files from a stream or as base64, download them by ID, unique ID or path, and show the progress of a transfer. |
| [Native AOT and trimming](300-guides/publish-with-native-aot.md) | Publish an application that uses the library as native code or trimmed, and serialise the models of the library without reflection. |
| [Now playing](300-guides/watch-now-playing.md) | Follow what the stations play with the live feed, ask for it once or at an interval, tune the reconnects and let a reverse proxy pass the feed through. |
| [Passkeys](300-guides/passkeys.md) | Register a passkey for the user of an API key from your own page or app, and list and delete the passkeys of that user. |
| [Station reports](300-guides/station-reports.md) | Read the song history, the listeners of now or of a period, the overview charts, the song requests and the SoundExchange report of a station. |
| [Telemetry](300-guides/trace-and-measure-the-calls.md) | Collect a trace and a duration for every call with OpenTelemetry, look at them without a collector, trace a whole download and add the HTTP requests. |
| [Testing](300-guides/test-your-code.md) | Test code that calls AzuraCast without a server, with a fake of one area or with a fake answer behind the real client. |
| [Troubleshooting](300-guides/troubleshoot-the-client.md) | Find the message or the symptom that you see, with its usual causes and the fix for each. |
| [Verify the package](300-guides/verify-the-package.md) | Prove that a package was built by the release workflow of this repository, and read the list of its dependencies from the SBOM. |
| [Webhooks](300-guides/receive-webhooks.md) | Receive the calls of a generic webhook in ASP.NET Core, protect the endpoint with a secret or a password, and create and test the webhook in AzuraCast or in code. |

## Reference

| Document | Summary |
|---|---|
| [Code map](400-reference/005-code-map.md) | Where to look first for every concern of the library, from the projects, the entry point and the request descriptions to the HTTP core, errors, serialisation and the live feed. |
| [Code map of the generator, tests and scripts](400-reference/015-code-map-tooling.md) | Where to look first for the generated models, the OpenAPI snapshot and patches, the generator, the tests and the scripts. |
| [Code map of the areas](400-reference/025-code-map-areas.md) | Which folder, interface, implementation and generated operations file each area of the client has, how it is reached from the client, and where the operation marks are checked. |
| [Code map of the test helpers](400-reference/035-code-map-test-helpers.md) | The helpers that the tests share, such as the handlers, hosts, fixtures and sample records, with what each one gives. |
| [Dependencies](400-reference/045-dependencies.md) | Every NuGet package of the repository with the projects that use it and why, the files that hold the versions, and the packages of the library and of the tests that have a version per framework. |
| [Dependency review](400-reference/055-dependency-review.md) | This repository's facts for the dependency release review, namely what the review covers, where versions are pinned, what the repository lacks and the known workarounds. |
| [Endpoint coverage](400-reference/065-endpoint-coverage.md) | Which AzuraCast operation each client method calls, for the public, account and administration scopes, and how the test enforces that every operation is covered. |
| [Endpoint coverage of the station scope](400-reference/075-endpoint-coverage-stations.md) | Which AzuraCast operation each station client method calls, except for media, playlists and podcasts, grouped by station area; the coverage test is on the first coverage page. |
| [Options](400-reference/085-options.md) | Every property of the three options classes with its default, range, meaning and the code that reads it, the configuration keys and how an invalid value surfaces. |
| [Exceptions](400-reference/095-exceptions.md) | The exception tree with properties and triggers, how an error answer is classified, what is never wrapped, and the redaction and caps. |
| [Log events](400-reference/105-log-events.md) | The log events of the library with IDs, levels, templates and call sites, what each level may carry, the switch for sensitive data and how the Trace records mask URL, headers and bodies. |
| [Telemetry](400-reference/115-telemetry.md) | The span and the duration measurement that every call gives, with their names, tags, error types and buckets, what is not measured, and how both differ from those of the HTTP client. |
| [Union measurements](400-reference/125-union-measurements.md) | What a C# union does when it leaves its assembly, measured with SDK 11.0.100 in spikes and checked on the generated models, covering the emitted code, Native AOT, JSON, compatibility and net10.0. |
| [Recorded error and success answers](400-reference/135-recorded-answers.md) | The kinds of error answers that the fixtures take from the server, the writes whose success answers the recorder keeps, and the success answers that it cannot cause. |
| [Endpoint coverage of the station content](400-reference/145-endpoint-coverage-station-content.md) | Which AzuraCast operation each client method of the media, playlists and podcasts areas of a station calls; the other station areas are on the station coverage page. |
| [Generated unions](400-reference/155-generated-unions.md) | Which properties the model generator writes as a C# union, which compositions stay a JsonElement, how a union is named and which compositions the snapshot holds. |

## Operations

| Document | Summary |
|---|---|
| [CI and the local check](500-operations/005-ci.md) | What this repository adds to the local check, which are its modules, steps and tools, the AOT check and CodeQL, where the check runs, and the checks that gate main. |
| [The checks of the texts](500-operations/010-text-checks.md) | The rules, parameters and exit codes of the conventions check, of the spelling check and of the checks of the pull request text, and the configuration of a project for every check. |
| [Workflows and Dependabot](500-operations/015-workflows-and-dependabot.md) | Each workflow with its trigger, jobs and permissions, its concurrency group, the pinned actions, and the Dependabot schedule and groups. |
| [The check of the PowerShell scripts](500-operations/020-powershell-check.md) | What Test-PowerShell.ps1 checks and formats, its parameters and exit codes, our own rules, the pinned modules and the rules that are off. |
| [Releases and backports](500-operations/025-releases.md) | Try a release, cut a release branch, publish the package and its site, publish the site again, backport a fix and deprecate a version with a serious fault. |
| [The local check](500-operations/030-local-check.md) | The parameters, parts and steps of Invoke-LocalCheck.ps1, the project module, the choice of the parts, the repeat, the stamp, the push, the commit status and the folders. |
| [Review a dependency bump](500-operations/035-review-a-dependency-bump.md) | The commands and steps of this repository for the review of a release of a dependency, from the release notes to the validation beyond the local check. |
| [The .NET steps of the local check](500-operations/040-dotnet-local-check.md) | The ready-made steps that restore, build and test a .NET solution in the local check, their parameters, and how a script reads a property of MSBuild. |
| [Local check tooling](500-operations/045-local-check-tooling.md) | Lookup tables for the secret scan, the check of the shell scripts, the Pester tests, the shared helpers and the folders that the local check of this repository uses. |
| [The hooks](500-operations/050-hooks.md) | What the Git hooks pre-commit and commit-msg and the hook of a coding agent refuse, what a computer needs for them, how they are switched on, and where the checks of a project go. |
| [Run the local check](500-operations/055-run-the-local-check.md) | Switch on the hooks, lint the scripts, run the local check with a push on the committed state, open the pull request and follow its two checks. |
| [CodeQL](500-operations/060-codeql.md) | The workflow and the local step that analyse the C# code and the workflows with CodeQL, the pinned packs, and the filter for results that are no findings. |
| [Parts of the local check](500-operations/065-local-check-parts.md) | The parts that this repository adds to the local check, and the rules from a changed path to the parts that it needs. |
| [Prove the AOT check fails](500-operations/075-prove-the-aot-check-fails.md) | Publish the AOT consumer with the property AotCheckUnsafe and see the publish fail with IL2057, which shows that the AOT check catches a call that the compiler cannot trim. |
| [The script tests on Linux](500-operations/080-script-tests-on-linux.md) | What the step Script tests on Linux runs in its container, what it needs, sees and keeps, and how Invoke-ScriptTest.ps1 runs the script tests by hand. |
| [Run CodeQL locally](500-operations/085-run-codeql-locally.md) | Run the part codeql of the local check, read its SARIF results, understand what it filters and how it analyses the workflows on Windows, and list a false positive. |
| [The choice of the script tests](500-operations/090-choice-of-the-script-tests.md) | Which folders of tests/scripts a run of the local check takes, what the test graph reads, and how the tests run. |
| [Update the OpenAPI snapshot](500-operations/095-update-the-openapi-snapshot.md) | Compare the AzuraCast document with the snapshot in a dry run, open the pull request with the script, then record the fixtures, fix the models and clients it names and run the local check. |
| [The OpenAPI snapshot](500-operations/105-openapi-snapshot.md) | The files of the OpenAPI snapshot, the tests that read it, and what the script that updates it does with which parameters. |
| [The form of a workflow](500-operations/110-form-of-a-workflow.md) | What the step Workflow form of the local check refuses in a workflow and in an action of the repository, each with its reason, and how a comment waives a rule. |
| [The pins of the actions](500-operations/120-pins-of-the-actions.md) | What the local check and Test-WorkflowPin.ps1 ask GitHub about each pinned action, what each finding means, and the exception for an advisory without a fix. |
| [The documentation check](500-operations/160-documentation-check.md) | The parameters, rules and notices of Test-Documentation.ps1, the links into neighbouring repositories, the files that it treats differently, the waiver for a line and the markers of the index. |
| [The pinned tools](500-operations/170-pinned-tools.md) | What the pin of a tool holds, in which file it stands, where the local check takes the tool from, and what to look at when a pin moves. |
| [The documentation site](500-operations/180-documentation-site.md) | The files and settings of the DocFX site, its icon, its steps in the local check with the project module, the workflows that publish it, and the tests that compile the C# blocks of a library. |
| [Publish the documentation site](500-operations/190-publish-the-documentation-site.md) | What the owner sets once on GitHub and at the DNS provider before the first publication of the documentation site, in order, and how to publish the site again by hand. |
| [The coverage of the local check](500-operations/210-coverage-of-the-local-check.md) | The ready-made step that measures which lines the tests of a .NET solution run, its parameters, what it needs, what its report holds and when it fails. |

## Templates

| Document | Summary |
|---|---|
| [Architecture](900-templates/architecture.md) | Template for a new architecture page. |
| [Guide](900-templates/guide.md) | Template for a new guide page. |
| [Knowledge](900-templates/knowledge.md) | Template for a new knowledge page. |
| [Reference](900-templates/reference.md) | Template for a new reference page. |
| [Rules](900-templates/rules.md) | Template for a new rules page. |
| [Runbook](900-templates/runbook.md) | Template for a new runbook page. |

## Site

| Document | Summary |
|---|---|
| [API Reference](site/api/index.md) | The start page of the API reference of the DocFX site, a map of the types to start from and their guides. |
| [AzuraCast.NET](site/index.md) | The home page of the DocFX site, which shows the package readme with the installation, a first call and the list of the guides. |
| [Breaking changes](site/breaking-changes/index.md) | The table of every breaking change of the library by version, with who is affected and how it shows, and the list of the versions with a page of their own. |
| [Breaking changes in version 0.24.3.2](site/breaking-changes/0.24.3.2.md) | The one breaking change of version 0.24.3.2, the new name of the public area, with the behaviour before and now, the reason and what to change in your code. |
| [Breaking changes in version 0.24.4](site/breaking-changes/0.24.4.md) | The five breaking changes of version 0.24.4, each with the behaviour before and now, the reason and what to change in your code. |
<!-- docs-index:end -->
