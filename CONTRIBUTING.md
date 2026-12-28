# Contributing to AzuraCast.NET

Thank you for wanting to help with AzuraCast.NET, a .NET client for the API of [AzuraCast](https://github.com/AzuraCast/AzuraCast).
This guide takes you from an idea to a merged pull request, one step at a time.
Each step links the page of the [handbook](docs/000-handbook/000-overview.md) that owns its rule and the reason for it, so you can read as much as you need.

Everyone who takes part follows the [code of conduct](CODE_OF_CONDUCT.md).

## Ways to help

| You want to | Do this |
|---|---|
| Get help with the library | Ask on the [Discord server](https://discord.gg/8j6kRAJ5AY), the support channel of the project |
| Talk an idea through | Start a [discussion](https://github.com/Sella-GH/AzuraCast.NET/discussions) |
| Report a call that fails or answers with wrong data | Fill in the [bug report](https://github.com/Sella-GH/AzuraCast.NET/issues/new?template=10-bug-report.yml) |
| Suggest a new ability of the library | Fill in the [feature request](https://github.com/Sella-GH/AzuraCast.NET/issues/new?template=20-feature-request.yml) |
| Report an AzuraCast operation, field or value that the library lacks | Fill in the [API coverage form](https://github.com/Sella-GH/AzuraCast.NET/issues/new?template=30-api-coverage.yml) |
| Report a page that is wrong, missing or unclear | Fill in the [documentation form](https://github.com/Sella-GH/AzuraCast.NET/issues/new?template=40-documentation.yml) |
| Report a vulnerability | Follow the [security policy](SECURITY.md), never a public issue |
| Change the code or the documents | Read on |

## Before you start

- **Pick or open an issue first.**
  The [open issues](https://github.com/Sella-GH/AzuraCast.NET/issues) list the work that is planned.
  Say in the issue that you would like to take it.
  For anything beyond a small fix, wait for the maintainer's answer, because a change of scope needs one ([working rules](docs/000-handbook/010-working-rules.md#scope-and-decisions)).
- **Know what the library promises.**
  It stays compatible with Native AOT and trimming, reads JSON through source-generated contexts only, and keeps API keys and host names out of code, tests, logs and documents, except in `Trace` records while `LogSensitiveData` is on; the [hard rules](AGENTS.md#hard-rules) sum these up.
- **Coding assistants** read [AGENTS.md](AGENTS.md), the guide for agents, before they start.

## Set up once

1. Fork the repository and clone your fork.
2. Install the .NET SDK that [global.json](global.json) asks for, the ASP.NET Core runtime of .NET 10, which the tests need too, and PowerShell 7.6 or newer; the [setup guide](docs/200-development/005-setup.md) has the details.
   With Docker or in GitHub Codespaces, the [dev container](docs/200-development/015-dev-container.md) instead brings all of this and switches on the hooks of step 3.
   On Windows, `pwsh scripts/New-ContributorBox.ps1 -Repository <address of your fork>` instead makes a WSL distribution with all of this and a local AzuraCast for the recording ([contributor box](docs/200-development/105-contributor-box.md)).
3. Switch on the Git hooks of the repository, which check every commit:

   ```bash
   git config core.hooksPath .githooks
   ```

4. Build and test once, so you know your machine is ready ([build and test](docs/200-development/025-build-and-test.md)):

   ```bash
   dotnet build AzuraCast.NET.slnx -c Release
   dotnet test --solution AzuraCast.NET.slnx -c Release
   ```

## Make your change

1. Create a branch named after the task, such as `samples/95-live-feed-watcher` ([commits and pull requests](docs/000-handbook/040-commits-and-prs.md#pull-requests)):

   ```bash
   git checkout -b <area>/<issue>-<short-name>
   ```

2. Find the pages that apply to your change in the [handbook overview](docs/000-handbook/000-overview.md#what-to-read-for-which-task).
   The ones most often missed:
   - Never edit a `*.g.cs` file: change the [model generator](docs/200-development/135-model-generator.md) or the OpenAPI patches and generate again.
   - Search the framework, the packages in use and this repository before you write a helper ([framework first](docs/000-handbook/010-working-rules.md#framework-first)).
   - Write British English and no em dash, also in comments ([writing style](docs/000-handbook/050-writing-style.md)).
   - Put no API key, password or real host name into code, tests, logs or documents ([security](docs/000-handbook/080-security.md#secrets-and-identifiers)).
   - A new AzuraCast operation follows [Add an endpoint](docs/200-development/155-add-an-endpoint.md).
3. Add or change the tests that prove your change.
   The library tests replay recorded answers of a local AzuraCast ([record test fixtures](docs/200-development/055-record-fixtures.md)).
4. Update the documents that describe what you changed ([the documentation pass](docs/000-handbook/030-documentation.md#after-every-change)).
5. Commit with a short imperative subject in British English of at most 72 characters, such as `Add the podcast episode filter`.
   A commit names only human authors, so leave out any `Co-Authored-By` or "Generated with" line of a coding assistant ([attribution](docs/000-handbook/040-commits-and-prs.md#attribution)).

## Check and push

The local check is the CI of this repository, and GitHub runs it on your pull request ([the local check](docs/500-operations/030-local-check.md), [its steps here](docs/500-operations/005-ci.md)).
Before you push, run the quick checks of what you changed, such as the tests of the changed code and the check of the documents, because they find a failure in seconds:

```bash
pwsh scripts/Test-Documentation.ps1
git push -u origin HEAD
```

The full run on your machine is optional.
It runs the parts that your change needs, such as the documentation check, the builds with warnings as errors, the tests and the Native AOT check, and pushes your branch when everything passes:

```bash
pwsh scripts/Invoke-LocalCheck.ps1 -Push
```

It prints `Local check OK.` and then pushes; a failure names the step and the fix.
The [runbook](docs/500-operations/055-run-the-local-check.md) walks through the run and its refusals.

## Open the pull request

1. Open the pull request against `main`, fill in the sections of the template and delete *Call-outs* when nothing applies ([pull requests](docs/000-handbook/040-commits-and-prs.md#pull-requests)).
   Write its title like a commit subject.
   A check refuses a title that is too long.
2. `main` requires the checks *Pull request check* and *Pull request text* ([the gate of main](docs/500-operations/005-ci.md#the-gate-of-main)), which GitHub runs for a pull request from a fork too.
   The first runs the local check, so push a fix when it fails; the second reads the title, the text and the commit messages, and an edit of the title or the text starts it again.
3. The maintainer asks Codex to review the pull request, and again after a later push ([the review loop](docs/000-handbook/060-code-review.md#the-automatic-review-loop)).
   Fix each real finding and answer each false one.
4. The maintainer reviews the change and merges it by squash.

## After the merge

Your first merged pull request adds you to [CONTRIBUTORS.md](CONTRIBUTORS.md), in the same pull request or by the maintainer right after.
Thank you for your contribution.

## Where to find things

| You look for | Read |
|---|---|
| Every document of the repository | The [documentation index](docs/README.md) |
| How the library works and why | The [architecture overview](docs/100-architecture/005-overview.md) |
| Where a concern lives in the code | The [code map](docs/400-reference/005-code-map.md) |
| Which AzuraCast operation each method calls | The [endpoint coverage](docs/400-reference/065-endpoint-coverage.md) |
| The packages in use and why | The [dependencies](docs/400-reference/045-dependencies.md) |
| How issues are typed and labelled | The pages [issues and labels](docs/000-handbook/020-issues-and-labels.md) and [area labels](docs/000-handbook/025-area-labels.md) |

## The licence of your contribution

Your contribution is released under the licence of the project, which is in [LICENSE](LICENSE).
