---
title: The coverage of the local check
type: reference
summary: The ready-made step that measures which lines the tests of a .NET solution run, its parameters, what it needs, what its report holds and when it fails.
audience: [agent, human]
covers: [scripts/LocalCheckCoverage.psm1]
last_reviewed: 2027-01-02
status: current
---

# The coverage of the local check

`Invoke-CoverageStep` of [LocalCheckCoverage.psm1](../../scripts/LocalCheckCoverage.psm1) runs the tests with `dotnet test` and `--no-build` and measures which lines they run.
It takes the parameters of [the .NET steps](040-dotnet-local-check.md#the-steps), stops a test run that hangs [as they do](040-dotnet-local-check.md#the-hang-limit), and runs after the build of the same configuration.

## The part and the step

These lines go into [the project module for .NET](040-dotnet-local-check.md#the-project-module-for-net):

```powershell
Import-Module (Join-Path $PSScriptRoot 'LocalCheckCoverage.psm1')

# In Part and Step of the module
@{ Name = 'coverage'; Needs = 'build'; OnRequest = $true }
@{
    Name = 'Coverage'
    Part = 'coverage'
    Action = {
        param($Context, $Log)
        Invoke-CoverageStep $Context $Log @script:Build -Configuration Release -HangTimeout 2m
    }
}
```

The part `coverage` waits for its name, because it runs the tests a second time and only measures: `-Part auto,coverage` adds it to what the change needs.

## What it measures

| Subject | Fact |
|---|---|
| Package | Every test project of `-Project` references `Microsoft.Testing.Extensions.CodeCoverage`. One without it refuses the arguments, and the step fails |
| What counts | The assemblies that `tests/code-coverage.xml` names, or the file of `-SettingsFile`, in the form of [its documentation](https://github.com/microsoft/codecoverage/blob/main/docs/configuration.md) |
| Configuration | One that writes symbols. With `DebugType` set to `none` the report holds no line, so take `Debug` when the release build has none |
| Report | One Cobertura report for all test projects and target frameworks, in `artifacts/coverage/coverage.cobertura.xml` or the file of `-Report`. Its paths are relative to the repository, so a report tool that runs in the root finds the files. A path that the build changed with `PathMap` to `./<project>/<file>` or `./<path from the root>` is changed back |
| Result | The table shows the share of the covered lines. A low share does not fail the step |
| Fails when | A test fails, the settings are missing or match no assembly, the assemblies have no symbols, or the report names a file outside the repository or a changed path that fits no file or several |
| Reports and dumps of each test project | In the log folder of the run |

A test that measures allocated memory gives another result with coverage, because the measured code allocates more.
Give such tests a trait and leave them out with `-Arguments '--filter-not-trait', 'Category=Allocation'`.
The test step still runs them.
