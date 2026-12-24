---
title: The gate and AzuraCast upstream
type: rules
summary: What gates main and what the local check runs here, how workflows start, where package versions stand, what framework first searches, and how to deal with the AzuraCast project.
audience: [agent, human]
covers: [scripts/LocalCheckProject.psm1, scripts/Update-OpenApiSnapshot.ps1, scripts/OpenApiPullRequest.psm1, src/AzuraCast.NET/AzuraCast.NET.csproj, .github/workflows/pull-request.yml, .github/workflows/pull-request-text.yml, .github/workflows/ci.yml, .github/workflows/codeql.yml]
last_reviewed: 2026-12-24
status: current
---

# The gate and AzuraCast upstream

These rules complete the [working rules](010-working-rules.md) with what holds only in this repository.

## The gate

1. **`main` requires the two checks that GitHub runs on a pull request,** *Pull request check* and *Pull request text* ([the gate of main](../500-operations/005-ci.md#the-gate-of-main)), and both have to pass before the merge.
   In a stack every layer passes them, so each one lands as one squash commit that was checked.
2. **The local check is the CI of this repository.**
   GitHub runs the same parts again on the pull request, so a failure that you find on your machine saves a round there.
   It scans the history for secrets, checks the documents and the conventions, and runs the parts that the change needs ([the parts](../500-operations/065-local-check-parts.md)).
   The parts check the workflows, the PowerShell scripts and their tests, the shell scripts, the Git hook, the builds with warnings as errors, the .NET tests, the package, the AOT check and the API site.
   The [runbook](../500-operations/055-run-the-local-check.md) says how to run it.

## Workflows

1. **The table `Trigger` in [LocalCheckProject.psm1](../../scripts/LocalCheckProject.psm1) lists every automatic trigger.**
   Every workflow may start on `workflow_dispatch` and `workflow_call`, and on another event only when the table gives it that event ([the workflows](../500-operations/015-workflows-and-dependabot.md#workflows)).
   The local check fails on any other trigger.
2. **These workflows run on `ubuntu-latest`:** [ci.yml](../../.github/workflows/ci.yml), [pull-request.yml](../../.github/workflows/pull-request.yml), [codeql.yml](../../.github/workflows/codeql.yml) and the job `build` of [site.yml](../../.github/workflows/site.yml).
   They build, test, publish with Native AOT, analyse the code or build the site, which takes the small runner longer than its limit or close to it.

## The branch of the snapshot

**`openapi/update` is a standing branch that a script fills.**
[Update-OpenApiSnapshot.ps1](../../scripts/Update-OpenApiSnapshot.ps1) commits the new snapshot, replaces the branch and opens its pull request ([the OpenAPI snapshot](../500-operations/105-openapi-snapshot.md)).
It is an exception to two general rules, because the script also runs in a workflow without a person:

- The name holds no number of an issue ([the names of branches](040-commits-and-prs.md#pull-requests)), so the next run finds the open pull request.
- The script pushes without the local check ([the gate and the push](010-working-rules.md#the-gate-and-the-push)), and the pull request says so.
  Whoever takes it over runs the check with the first own push.

## The version

**The version of the library follows AzuraCast and is no semantic version** ([the version scheme](../500-operations/025-releases.md#the-version-scheme)).
This replaces the two schemes of the general [rules for releases](010-working-rules.md#releases), because a consumer picks the package by the version of the server.

## Framework first

**The framework is the base class library and `Microsoft.Extensions.*`.**
Search both before you write a helper, a parser or a wrapper.
The search of the repository covers the library, the samples, the tools and the test projects.
The line `Framework first: checked` in the pull request names it, for example with "this repository included" ([framework first](010-working-rules.md#framework-first)).

## Package versions

1. **The versions of the `Microsoft.Extensions.*` packages of the library stand in [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj), one set for each target framework.**
   These versions are an exception to the one central place of the [dependency rules](010-working-rules.md#dependencies), because each framework takes a line of its own ([library packages per framework](../400-reference/045-dependencies.md#library-packages-per-framework)).
   Test projects that need another version on each framework do the same with `VersionOverride` ([their packages](../400-reference/045-dependencies.md#per-framework-packages-of-the-test-projects)).
   All of them follow the rule for the latest patch like every other package.

## The AzuraCast project

1. **Report nothing to the AzuraCast project.**
   AzuraCast does not want issues or pull requests written by AI, so an agent opens none there and offers none.
   A bug there and its workaround go into an issue or a plan of this repository instead.
2. **Settle the behaviour of the server from the AzuraCast source before you wait for a server.**
   The source is public in the [AzuraCast repository](https://github.com/AzuraCast/AzuraCast), and it answers much of what the OpenAPI document leaves open or gets wrong: the routes in `backend/config/routes/`, the controllers in `backend/src/Controller/Api/` and the webhook connectors in `backend/src/Webhook/Connector/`.
   Cite the file, the line and the commit that you read, so that others can check it after the next release.
   What only a running server shows, such as the wire format of a serialised entity, comes from the recordings of [Record test fixtures](../200-development/055-record-fixtures.md).
