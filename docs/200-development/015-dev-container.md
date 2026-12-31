---
title: Open the dev container
type: guide
summary: Open the repository in a container that holds every tool of the setup, on macOS, Linux, Windows or GitHub Codespaces, and run the local check in it.
audience: [agent, human]
covers: [.devcontainer/**, scripts/contributor-box/30-packages.sh, scripts/contributor-box/dotnet.sh, scripts/tool-pins.json]
last_reviewed: 2026-12-25
status: current
---

# Open the dev container

The dev container in [.devcontainer/](../../.devcontainer/) brings the tools of the [setup](005-setup.md), so the local check runs in a fresh clone without another installation.
The exception is Docker, which the container does not hold, so [one step is skipped there](#check-the-result).
It holds no AzuraCast: to record fixtures, follow [Record test fixtures](055-record-fixtures.md) on your own machine.

## Before you start

- For a container on your machine: a running [Docker](https://docs.docker.com/get-started/get-docker/) and Visual Studio Code with the extension [Dev Containers](https://marketplace.visualstudio.com/items?itemName=ms-vscode-remote.remote-containers), or the [Dev Container CLI](https://github.com/devcontainers/cli).
  The image takes about 4 GB of disk space (measured on 2026-12-22).
- For GitHub Codespaces: nothing but a browser.

## Steps

### Open the repository in the container

Choose one way:

- **Visual Studio Code:** run the command *Dev Containers: Clone Repository in Container Volume* and name the repository or your fork.
- **GitHub Codespaces:** choose *Code*, *Codespaces* and *Create codespace* on the page of the repository or of your fork.
- **Dev Container CLI:** run it in a clone that you use for the container alone:

  ```bash
  devcontainer up --workspace-folder .
  devcontainer exec --workspace-folder . bash
  ```

Give the container a clone of its own, because a restore writes the paths of its machine into `artifacts/`, and a build on the other side then does not find its packages.
A Git worktree does not work as that clone, because its Git folder lies outside the folder that the container sees.

On Windows, keep the clone for the Dev Container CLI inside a WSL distribution, such as in `~/src`, and run the CLI there, with the WSL integration of Docker Desktop switched on for that distribution.
The CLI mounts the folder of the clone, and a container reads and writes a folder of a Windows drive much more slowly: `git status` in a clone of this repository took more than a second there and less than a tenth of a second in the file system of Linux (2026-12-25).
*Clone Repository in Container Volume* of Visual Studio Code needs no such step, because it keeps the clone in a volume of Docker ([disk performance](https://code.visualstudio.com/remote/advancedcontainers/improve-performance)).

### Sign in to GitHub

Sign in once if you want to use `gh`, for example to open a pull request; in a codespace it already uses the token of the codespace:

```bash
gh auth login
```

## What the container holds

| What | Where it comes from |
|---|---|
| The SDK | [global.json](../../global.json), installed by [dotnet.sh](../../scripts/contributor-box/dotnet.sh) into `~/.dotnet` |
| The .NET 10 runtime with ASP.NET Core | The newest patch, installed by the same script |
| The base image | Pinned by its digest in the [Dockerfile](../../.devcontainer/Dockerfile), which [Dependabot](../../.github/dependabot.yml) moves |
| `clang`, `zlib1g-dev` and PowerShell | [30-packages.sh](../../scripts/contributor-box/30-packages.sh), which the [contributor box](105-contributor-box.md) runs too |
| The version of PowerShell | The oldest one that the scripts run on, the pin `oldest-powershell` of [tool-pins.json](../../scripts/tool-pins.json), checked against its SHA-256 |
| The GitHub CLI | Its own package repository, added by the Dockerfile |
| Pester and PSScriptAnalyzer | The pins of the same file, installed by [Install-PinnedModules.ps1](../../.devcontainer/Install-PinnedModules.ps1) when the container is created |
| The Git hooks, switched on, and the extensions of Visual Studio Code | [devcontainer.json](../../.devcontainer/devcontainer.json) |

When `global.json` moves to a newer SDK, rebuild the container (*Dev Containers: Rebuild Container*, or `devcontainer up` with `--remove-existing-container`).

## Check the result

Run every part of the local check but `coverage` and `codeql` in the container:

```bash
pwsh scripts/Invoke-LocalCheck.ps1 -Part all
```

Every step in the table at the end reports `PASS`, except *Dockerfile check*, which reports `SKIP`, because the container holds no Docker.
*Script tests on Linux* passes, because the tests of the run were on Linux already.

A run with a skipped step is no pass and writes [no stamp](../500-operations/030-local-check.md#skipped-steps).
So `-Push` does not push from the container when the run holds the part `dockerfiles`, which a change of a Dockerfile brings, and so does a change that [takes all parts](../500-operations/030-local-check.md#which-parts-run).
Run the last check before such a push where Docker runs.

## Related

- [Build, pack and test](025-build-and-test.md) is the next step.
- [Set up the development environment](005-setup.md) installs the same tools without a container.
- [Make a contributor box on Windows](105-contributor-box.md) adds a local AzuraCast with test data.
