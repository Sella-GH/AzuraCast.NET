---
title: Run CodeQL locally
type: runbook
summary: Run the part codeql of the local check, read its SARIF results, understand what it filters and how it analyses the workflows on Windows, and list a false positive.
audience: [agent, human]
covers: [scripts/LocalCheckCodeQL.psm1, scripts/SarifFilter.psm1, .github/codeql/**, .github/workflows/codeql.yml]
last_reviewed: 2026-12-25
status: current
---

# Run CodeQL locally

Use this runbook for a security-relevant change, or when the CodeQL workflow reports something, to get the same analysis without GitHub.
[CodeQL](060-codeql.md) describes the analysis, its step and its filter, [the tools](005-ci.md#tools) list the pins and downloads of this repository, and the [table of steps](005-ci.md#the-steps-of-this-repository) holds the step.
Follow it from the top; do not skip a check.

**Last run:** 2026-12-23 on Windows: steps 1 and 2 and [A false positive](#a-false-positive).

## Before you start

- The disk space that [the local step](060-codeql.md#the-local-step) needs, and room for the archive of the CodeQL bundle, which the first run downloads and checks against its pinned SHA-256.
- A clean working tree: the part analyses the files as they are on disk, and only a run on a clean working tree writes the [stamp](030-local-check.md#the-stamp).

## Steps

1. Run the part on its own, because the automatic choice of parts never picks it:

   ```bash
   pwsh scripts/Invoke-LocalCheck.ps1 -Part codeql
   ```

   The step analyses the C# code and the workflows ([Local CodeQL](005-ci.md#local-codeql)).

   **Expect:** the step passes.
   **Otherwise:** the log lists the count per rule and the first 20 results, and each entry of the filter whose count does not hold; fix the cause, or read the SARIF files of step 2.
2. Read the SARIF files in the `codeql-sarif` folder of the log folder of the run, whose path the run prints before its first step.
   The C# results have passed through [sarif-filter.txt](../../.github/codeql/sarif-filter.txt), and [Local CodeQL](005-ci.md#local-codeql) says what it removes and what fails the step.

   **Expect:** no result remains, and every count holds.
   **Otherwise:** each result names its rule and location; a real finding is fixed in code, never suppressed to pass.
   A result that is no finding goes into the filter as [A false positive](#a-false-positive) describes; an entry whose count is too high lost a result, so lower the count, or delete the entry when it removes none.
   A count that is too low means a new result, which the filter has removed from the SARIF file: the log of the step lists it under *Removed by*, so judge it there.

## A false positive

An entry of [sarif-filter.txt](../../.github/codeql/sarif-filter.txt) is only for a result that [the filter](060-codeql.md#the-filter) allows to list, such as an object that a handler hands to its caller, which the query cannot follow.

1. Add the entry in the [syntax of the filter](060-codeql.md#the-filter) and run [step 1](#steps) again:
   - Write it under a comment line that gives the reason and the date, in the form `-tests/AzuraCast.NET.Recorder/FixtureRecorder.cs:cs/web/xss =1`, whose count is the number of results of the rule in the file.
   - Name the entry and its reason in the description of the pull request, so that the review decides whether it is a false positive.

   **Expect:** the step passes, and the log lists the removed result with the line of the entry.
   **Otherwise:** the log lists the results that are left, up to 20, and each entry whose count does not hold; correct the entry.

## Afterwards

- The databases, and the source files that the C# extractor copies and does not delete, are in a folder that the step deletes, in the temporary folder or under the [storage root](045-local-check-tooling.md#the-storage-root), so nothing is left to clean up.
- On Windows, [the local step](060-codeql.md#the-local-step) says how the script policy of Windows PowerShell affects the analysis of the workflows.
