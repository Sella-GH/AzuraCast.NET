---
title: Run CodeQL locally
type: runbook
summary: Run the part codeql of the local check, read its SARIF results, understand what it filters and how it analyses the workflows on Windows, and list a false positive.
audience: [agent, human]
covers: [scripts/LocalCheckCodeQL.psm1, scripts/SarifFilter.psm1, .github/codeql/**, .github/workflows/codeql.yml]
last_reviewed: 2026-12-24
status: current
---

# Run CodeQL locally

Use this runbook for a security-relevant change, or when the CodeQL workflow reports something, to get the same analysis without GitHub.
The pins and the download of the CodeQL CLI and its packs are in [the tools](005-ci.md#tools), and the step in the [table of steps](005-ci.md#the-steps-of-this-repository).
Follow it from the top; do not skip a check.

**Last run:** 2026-12-23 on Windows: steps 1 and 2 and [A false positive](#a-false-positive).

## Before you start

- About 1.3 GB of disk (2026-12-24, on Windows) for the unpacked CodeQL bundle, and room for its archive, which the first run downloads and checks against its pinned SHA-256.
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

An entry of [sarif-filter.txt](../../.github/codeql/sarif-filter.txt) is for a result that is no finding: the query cannot follow the code, such as an object that a handler hands to its caller, or the code does on purpose what the rule warns about, for a reason that the code or the handbook gives.
A result that a change of the code would remove without making the code worse is fixed instead.

1. Add the entry and run [step 1](#steps) again:
   - Write it under a comment line that gives the reason and the date, in the syntax of [filter-sarif](https://github.com/advanced-security/filter-sarif): a `-`, the path of the file, a colon and the rule, such as `-tests/AzuraCast.NET.Recorder/FixtureRecorder.cs:cs/web/xss`.
   - End it with a space and `=<count>`, the number of results of the rule in the file, so that a later result of the same rule in the same file fails the step; the workflow removes the count, because filter-sarif matches only a file and a rule, not a line.
   - Name the entry and its reason in the description of the pull request, so that the review decides whether it is a false positive.

   **Expect:** the step passes, and the log lists the removed result with the line of the entry.
   **Otherwise:** the log lists the results that are left, up to 20, and each entry whose count does not hold; correct the entry.

## Afterwards

- The databases, and the source files that the C# extractor copies and does not delete, are in a folder that the step deletes, in the temporary folder or under the [storage root](045-local-check-tooling.md#the-storage-root), so nothing is left to clean up.
- On Windows the extractor of the workflows runs a script in Windows PowerShell 5.1 (`powershell.exe`), whose default policy on Windows 10 and 11, `Restricted`, forbids every script, even when the policy of PowerShell 7 allows scripts.
  The step therefore sets `PSExecutionPolicyPreference` to `Bypass` for that one call, which the extractor inherits, and restores it afterwards, so the policies of the machine and of your shell stay as they are.
  A policy that Group Policy sets still wins; the step then fails with `database create for actions failed`, and the log shows the refused script.
