---
title: Set up the development environment
type: guide
summary: Install the .NET SDK that global.json selects and the runtime of the samples, choose an editor, and check that the solution restores.
audience: [agent, human]
covers: [global.json, NuGet.Config, AzuraCast.NET.slnx, .editorconfig, .githooks/**]
last_reviewed: 2026-12-25
status: current
---

# Set up the development environment

Follow this guide once on a new machine, before you build the solution.
It leaves you with an SDK that matches the repository, a working restore, the Git hooks and an editor that applies the code style.
To work in a container or in GitHub Codespaces instead, [open the dev container](015-dev-container.md), which holds all of these tools but Docker.

## Before you start

- A Git client and a clone of the repository.
- Network access to nuget.org: [NuGet.Config](../../NuGet.Config) names it as the only package source.
- For the local check, the Git hooks and the documentation check: PowerShell 7.6 or newer (`pwsh`).
- For the Git hooks: Bash 4.4 or newer as the first `bash` on the `PATH`, which macOS and GitHub Desktop on Windows need [one more step](../500-operations/050-hooks.md#what-a-computer-needs) for.
- For the *Dockerfile check* of the local check, and on Windows and macOS also for its *Script tests on Linux*: [Docker](https://docs.docker.com/get-started/get-docker/).
  Without it the step is [skipped](../500-operations/030-local-check.md#skipped-steps), and because this project allows no skip, the run writes no stamp and `-Push` does not push.
- For the AOT check of the local check: the linker of native AOT, which is the C++ build tools of Visual Studio on Windows, `clang` and `zlib1g-dev` on Linux and Xcode on macOS ([CI](../500-operations/005-ci.md)).
- For pull requests from the command line and the scripts that ask GitHub, such as the update of the OpenAPI snapshot: the [GitHub CLI](https://cli.github.com/) (`gh`), signed in.

## Steps

### Install the .NET SDK

Install the .NET SDK of [global.json](../../global.json) from <https://dotnet.microsoft.com/download>.
The file names the oldest SDK that fits as `sdk.version`, and `rollForward` is `latestFeature`, so any newer SDK of the same major and minor version is used.
`allowPrerelease` is `false`: preview SDKs are ignored.

### Install the .NET runtimes

Install the .NET 11 runtime if your SDK does not bring it, and the ASP.NET Core runtime of .NET 10, which brings the base runtime.
The samples in [samples/](../../samples/) target net11.0, so `dotnet run` needs that runtime.
The tests run on net10.0 and net11.0, so `dotnet test` and the local check need both runtimes; the build of both frameworks needs only the SDK.
The targeting packs of net10.0 and net11.0 come from NuGet during the restore.

### Install the SDK and the runtimes on macOS

On macOS, install the SDK and both runtimes into `~/.dotnet-local` with the official [install script](https://learn.microsoft.com/dotnet/core/tools/dotnet-install-script) instead of using the `dotnet` of Homebrew.
Homebrew brings only the .NET 11 runtime, so the net10.0 tests fail to start, and its native AOT pack links OpenSSL (`-lssl`), which the linker does not find, so the AOT check fails (tried on 2026-12-21).
The SDK from the script takes its native AOT pack from NuGet, which links no OpenSSL.

```bash
curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$TMPDIR/dotnet-install.sh"
bash "$TMPDIR/dotnet-install.sh" --jsonfile global.json --install-dir ~/.dotnet-local --no-path
bash "$TMPDIR/dotnet-install.sh" --runtime dotnet --channel 10.0 --install-dir ~/.dotnet-local --no-path
bash "$TMPDIR/dotnet-install.sh" --runtime aspnetcore --channel 10.0 --install-dir ~/.dotnet-local --no-path
```

Put the folder first on the `PATH` and set `DOTNET_ROOT` to it in every shell that builds, tests or runs the local check, for example in `~/.zprofile`; the test applications start through `DOTNET_ROOT`, not through the `PATH`:

```bash
export DOTNET_ROOT="$HOME/.dotnet-local"
export PATH="$HOME/.dotnet-local:$PATH"
```

`dotnet --list-runtimes` then lists `Microsoft.NETCore.App` 10.0 and 11.0 and `Microsoft.AspNetCore.App` 10.0 from `~/.dotnet-local`.
The Homebrew installation stays as it is, and deleting the folder removes the local one.

### Check the SDK

Check the SDK from the repository root:

```bash
dotnet --version
```

### Open the solution

Open [AzuraCast.NET.slnx](../../AzuraCast.NET.slnx) in your editor.
Any editor that reads [.editorconfig](../../.editorconfig) works; the build enforces the code style anyway (`EnforceCodeStyleInBuild`).
- Visual Studio 2026 or newer opens `.slnx` files directly.
- JetBrains Rider and Visual Studio Code with the C# Dev Kit open it as well.

### Restore the packages

Restore the packages:

```bash
dotnet restore AzuraCast.NET.slnx
```

### Switch on the Git hooks

Switch on the Git hooks of the repository, once per clone:

```bash
git config core.hooksPath .githooks
```

The [pre-commit hook](../500-operations/050-hooks.md#the-pre-commit-hook) checks what a commit stages, and the [commit-msg hook](../500-operations/050-hooks.md#the-commit-msg-hook) checks its message.
Both need `pwsh` and `bash` in the versions of [Before you start](#before-you-start).

## Check the result

`dotnet --version` prints an `11.0.x` version, and the restore ends with no warning.
When the SDK is older than the one of `global.json`, the command fails with a message that names `global.json`.

## Related

- [Build and test](025-build-and-test.md) is the next step.
- [Run the sample](035-run-the-sample.md) calls your own AzuraCast instance.
- [Open the dev container](015-dev-container.md) brings all of this in a container.
- [Make a contributor box on Windows](105-contributor-box.md) sets up these tools, except the GitHub CLI, in a fresh WSL distribution.
