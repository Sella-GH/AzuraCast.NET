---
title: Workflows and Dependabot
type: reference
summary: Each workflow with its trigger, jobs and permissions, its concurrency group, the pinned actions, and the Dependabot schedule and groups.
audience: [agent, human]
covers: [.github/workflows/**, .github/dependabot.yml, .github/lychee.toml]
last_reviewed: 2026-12-25
status: current
---

# Workflows and Dependabot

This page lists the workflows on GitHub, the actions they pin and how Dependabot updates them.
The [local check](005-ci.md#the-local-check) is the CI of this repository, and it refuses a workflow that starts by itself on an event that the table `Trigger` of [LocalCheckProject.psm1](../../scripts/LocalCheckProject.psm1) does not give it ([workflows](../000-handbook/015-gate-and-upstream.md#workflows)).

## Workflows

| Workflow | Trigger | Jobs | Permissions |
|---|---|---|---|
| [pull-request.yml](../../.github/workflows/pull-request.yml) | `pull_request` | `local-check` on `ubuntu-latest`, as [parallel jobs](005-ci.md#the-jobs-of-a-pull-request) that together run what `-Part auto,coverage` does: .NET and the linker as in [`ci.yml`](../../.github/workflows/ci.yml), `Invoke-LocalCheck.ps1 -Base <base> -Part <parts of the job that the change needs> -Strict`; the job with the coverage uploads `artifacts/coverage/coverage.cobertura.xml` as the artifact `coverage`; `check` on `ubuntu-slim`, which fails unless every job passed; a new push cancels the run of the earlier one | `contents: read` |
| [pull-request-text.yml](../../.github/workflows/pull-request-text.yml) | `pull_request`, also when the title or the text is edited | `text` on `ubuntu-slim`: the [checks of the pull request text](010-text-checks.md#the-checks-of-the-pull-request-text) | `contents: read` |
| [ci.yml](../../.github/workflows/ci.yml) | `push` to `main`, `workflow_dispatch`, `workflow_call` (from [release.yml](../../.github/workflows/release.yml)) | `local-check` on `ubuntu-latest`, as [parallel jobs](005-ci.md#the-jobs-of-the-ci-workflow) that together run every part of `all`: .NET from [global.json](../../global.json) plus the .NET 10 runtime, `clang` and `zlib1g-dev` for the AOT check, `Invoke-LocalCheck.ps1 -Part <parts of the job> -Strict`; the job that packs uploads `artifacts/package/release/` as the artifact `package` | `contents: read` |
| [release.yml](../../.github/workflows/release.yml) | `workflow_dispatch` with the input `dry-run` (default `true`) | `ci`; `verify` on `ubuntu-slim`: [scripts/Test-Release.ps1](../../scripts/Test-Release.ps1), then the artifact `package` of `ci` is downloaded and must hold exactly the `.nupkg` and `.snupkg` of the version that the script reports, so nothing is packed again; `publish` on `ubuntu-slim` (no dry run, environment `release`): downloads that artifact, attests the build provenance of both files, NuGet trusted publishing, `dotnet nuget push`, tag `v<version>`, GitHub release with both files; `site` after `publish`, when `Test-Release.ps1` finds the branch to be the newest release branch: [site.yml](../../.github/workflows/site.yml) | `contents: read`; `publish` adds `attestations: write`, `contents: write` and `id-token: write`, `site` adds `pages: write` and `id-token: write` |
| [site.yml](../../.github/workflows/site.yml) | `workflow_dispatch` on a release branch, `workflow_call` (from `release.yml`) | `build` on `ubuntu-latest`: .NET from `global.json`, `Invoke-LocalCheck.ps1 -Part site -Strict`, `docs/site/_site/` as the Pages artifact; `deploy` on `ubuntu-slim` (environment `github-pages`): publishes it to GitHub Pages ([the documentation site](180-documentation-site.md#the-workflow)) | `contents: read`; `deploy` has `pages: write` and `id-token: write` only |
| [codeql.yml](../../.github/workflows/codeql.yml) | `schedule` (Monday, 04:23 UTC), `workflow_dispatch` | `analyze` for `actions` and `csharp`; for `csharp` it builds [AzuraCast.NET.slnx](../../AzuraCast.NET.slnx) in Release, removes the alerts that [sarif-filter.txt](../../.github/codeql/sarif-filter.txt) names and uploads the rest; the packs are in [codeql-config.yml](../../.github/codeql/codeql-config.yml) | `contents: read`, `security-events: write` |
| [backports.yml](../../.github/workflows/backports.yml) | `issue_comment` of the owner, a member or a collaborator on a pull request, starting with `/backport to release/` | `backport` on `ubuntu-slim`: reads the release branch from the comment, then [backport-action](https://github.com/korthout/backport-action) copies the merged commit to a new branch and opens a pull request against the release branch | `contents: read`; the job `contents: write`, `pull-requests: write` |
| [openapi-snapshot.yml](../../.github/workflows/openapi-snapshot.yml) | `schedule` (every day, 05:37 UTC), `workflow_dispatch` with the optional input `ref`, an AzuraCast tag or branch, passed as `-Ref` | `update` on `ubuntu-slim`: .NET from `global.json` plus the .NET 10 runtime for the overlay tool, the bot's Git identity, [scripts/Update-OpenApiSnapshot.ps1](../../scripts/Update-OpenApiSnapshot.ps1) ([Update the OpenAPI snapshot](095-update-the-openapi-snapshot.md)) | `contents: read`; the job `contents: write`, `pull-requests: write` |
| [links.yml](../../.github/workflows/links.yml) | `schedule` (Monday, 05:17 UTC), `workflow_dispatch` | `links` on `ubuntu-slim`: [lychee-action](https://github.com/lycheeverse/lychee-action) checks the `http` and `https` links of every Markdown file, with the exceptions of [lychee.toml](../../.github/lychee.toml) | `contents: read` |

- A release runs on GitHub and never on a machine, because NuGet trusted publishing needs the identity of a GitHub workflow ([releases runbook](025-releases.md)).
  A release from the newest release branch publishes that branch's site as well, so the site documents the newest package on nuget.org and not the unreleased state of `main`; a run of `site.yml` by hand publishes a release branch again, for example after a backported fix of a guide ([publish the site again](025-releases.md#publish-the-site-again)).
- Every workflow but `backports.yml` has a concurrency group ([the form of a workflow](110-form-of-a-workflow.md)).
  A newer run cancels the older one in the two workflows of the same pull request, in `codeql.yml` for the same ref and in `links.yml`, and a newer merge into `main` cancels the run of `ci.yml` for the one before.
  A run of `release.yml`, `site.yml` or `openapi-snapshot.yml` that has started ends, because it can be about to publish or to push.
  Of the runs that wait, `release.yml` and `openapi-snapshot.yml` keep every one, because each can be for another version, and `site.yml` keeps only the newest, which holds everything of the older ones.
  `backports.yml` has no group, because a group drops a run that waits when the next comment comes.
- `release.yml` and `site.yml` use no cache, because nobody signs or checks one ([caches](../000-handbook/340-workflows.md#caches)), and `Publish` in [LocalCheckProject.psm1](../../scripts/LocalCheckProject.psm1) names both.
  Only `codeql.yml` may write one, because no pull request starts it.
- The two workflows of a pull request are separate, because an edit of the text starts its check again and must not repeat the builds, and a job that is skipped would count as passed.
- `ci.yml` and `pull-request.yml` repeat the steps that set up .NET and the native AOT linker instead of sharing a composite action ([one job per file](../000-handbook/070-code-layout.md#one-job-per-file)).
  actionlint checks the script of a step in a workflow but not in a composite action, and the documentation of Dependabot does not say that it updates a pin in `.github/actions/` (checked on 2026-12-24).
  A change of these steps goes into both files.
- The OpenAPI snapshot update runs every day, and you can also start it by hand from `openapi-snapshot.yml` or run it locally.
  The scheduled run does nothing while a pull request of `openapi/update` is open, because the script replaces the branch and with it the fixtures and fixes that someone pushed to it.
- [The gate of main](005-ci.md#the-gate-of-main) says what the checks wait for on a pull request that a workflow opened, such as the snapshot update or a backport.
- A schedule runs on `main` only, and GitHub switches it off in a public repository after 60 days without activity (checked on 2026-12-23); **Actions** > the workflow > **Enable workflow** switches it on again.
- CodeQL does not run on a pull request, because its upload needs a write permission; the [local run](085-run-codeql-locally.md) covers a security-relevant change.

## Pinned actions

Every action is pinned to a full commit SHA with its version as a comment in the [workflow files](../../.github/workflows/), and Dependabot updates both together, except in the workflows that [its table](#dependabot) leaves out.

- `actions/checkout`
- `actions/setup-dotnet`
- `actions/upload-artifact`
- `actions/download-artifact`
- `actions/upload-pages-artifact`
- `actions/deploy-pages`
- `actions/attest`
- `NuGet/login`
- `github/codeql-action` (`init`, `analyze`, `upload-sarif`)
- `korthout/backport-action`
- `lycheeverse/lychee-action`

Each job asks for the permissions it writes, as the table of [workflows](#workflows) lists them.

## Dependabot

[.github/dependabot.yml](../../.github/dependabot.yml) checks once a week, on Wednesday at 18:00 UTC, groups the updates into as few pull requests as possible, assigns `Sella-GH` and prefixes the commit subject as the table says ([commits and pull requests](../000-handbook/040-commits-and-prs.md#commits)).
An agent may merge the pull requests of Dependabot without asking ([reviews and merges](../000-handbook/010-working-rules.md#reviews-and-merges)), and no pull request merges before its two checks pass ([the gate of main](005-ci.md#the-gate-of-main)).
A pull request that bumps a dependency is reviewed with the [runbook](035-review-a-dependency-bump.md) and the [dependency review](../400-reference/055-dependency-review.md).
Dependabot cannot read [scripts/tool-pins.json](../../scripts/tool-pins.json) and [scripts/tool-pins-project.json](../../scripts/tool-pins-project.json), so [scripts/Update-ToolPin.ps1](../../scripts/Update-ToolPin.ps1) lists and moves those pins ([move a pin of a tool](035-review-a-dependency-bump.md#move-a-pin-of-a-tool)).

| Ecosystem | Prefix | Pull requests | What is left out |
|---|---|---|---|
| `github-actions` | `[Actions]` | One for all action updates together (the multi-ecosystem group `actions`) | the general workflows `backports.yml`, `links.yml`, `pull-request-text.yml` and `site.yml`, whose next version brings the new pins |
| `dotnet-sdk` | `[.NET SDK]` | One for the SDK of [global.json](../../global.json) | a new major, which is the [major move](../000-handbook/155-dotnet-major-move-of-the-library.md) |
| `nuget` for the folders `/samples/*`, `/src/AzuraCast.NET`, `/tests/AzuraCast.NET.*`, `/tests/Documentation.Tests` and `/tools/*`, with [Directory.Packages.props](../../Directory.Packages.props) and the .NET tools of [.config/dotnet-tools.json](../../.config/dotnet-tools.json) | `[NuGet]` | At most two: `analyzers` (`Meziantou.*`, `Microsoft.CodeAnalysis.*`, `Roslynator.*`, `SonarAnalyzer.*`) and `deps` (the rest) | every minor and major update, which is a task of its own ([working rules](../000-handbook/010-working-rules.md#dependencies)); `Microsoft.CodeAnalysis.CSharp`, which only the general projects use; `PolySharp`, which the RUL analysers use too, so the library takes their version by hand; the folders of the general projects ([src/CodeRules.Analyzers/](../../src/CodeRules.Analyzers/), [tests/CodeRules.GuideBlocks/](../../tests/CodeRules.GuideBlocks/) and their tests), whose next version brings the new packages, because `exclude-paths` has no effect for NuGet |
| `docker`, the base image of the dev container in [.devcontainer/](../../.devcontainer/) | `[Docker]` | One for the base image (the group `docker`) | a new major |
