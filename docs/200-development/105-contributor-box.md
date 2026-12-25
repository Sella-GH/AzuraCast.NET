---
title: Make a contributor box on Windows
type: guide
summary: Create a fresh Ubuntu 26.04 WSL distribution that builds, tests and records fixtures for this repository, with a local AzuraCast and test data, ready for the seed, and remove it again.
audience: [agent, human]
covers: [scripts/New-ContributorBox.ps1, scripts/ContributorBox.psm1, scripts/contributor-box/**]
last_reviewed: 2026-12-25
status: current
---

# Make a contributor box on Windows

The contributor box is a throwaway WSL distribution with everything a contributor needs: the tools of the [setup](005-setup.md) except the GitHub CLI, a clone of the repository, Docker Engine and a local AzuraCast with test data.
Use it to build, test and [record fixtures](055-record-fixtures.md) without touching the Docker or the AzuraCast of the rest of the machine.
The box ends ready for the [seed](095-seed-the-server.md): the seed list and the history script stay your steps.

## Before you start

- Windows with [WSL](https://learn.microsoft.com/windows/wsl/install) 2.4 or newer, which `wsl.exe --install --name` needs, and PowerShell 7.6 or newer (`pwsh`).
- About 15 minutes, several gigabytes of disk space and network access: the AzuraCast image alone is about 3 GB (2026-12-20).
- Free ports: the web port (18080 by default) on `127.0.0.1` of Windows, and the same port in the WSL network.
- The box holds no secret of yours: its key is made up and stays in the box.

## Steps

### Run the script

Run [New-ContributorBox.ps1](../../scripts/New-ContributorBox.ps1) from the repository root:

```powershell
pwsh scripts/New-ContributorBox.ps1
```

`-Name` (default `azuracast-net`), `-Distribution` (`Ubuntu-26.04`), `-Repository` (what to clone, which can be a fork: a URL that needs no sign-in, because nobody is signed in to a Git host in the box, or the path of a clone on Windows such as `/mnt/s/src/Sella-GH/AzuraCast.NET`), `-UserName` (`contrib`) and `-WebPort` (`18080`) change the defaults.
The script refuses a name that a distribution already has and a web port that is taken.
With `-WhatIf` it names the box and installs nothing.

### Enter the box

Enter the box:

```powershell
wsl -d azuracast-net
```

### Continue with the seed

Continue with the [seed](095-seed-the-server.md) inside the box, in `~/src/AzuraCast.NET`.

## Without WSL

The same provisioning runs on a bare Ubuntu 26.04 machine without WSL: run [provision.sh](../../scripts/contributor-box/provision.sh) there:

```bash
sudo bash scripts/contributor-box/provision.sh
```

It leaves out the namespace, the forward and `/etc/wsl.conf`, and AzuraCast listens on the machine's port 80.

## What the box holds

| What | Where |
|---|---|
| The user, with passwordless sudo because the box is a throwaway | `contrib` |
| The clone, with the Git hooks switched on and the solution restored | `~/src/AzuraCast.NET` |
| The SDK of [global.json](../../global.json) and the .NET 10 runtime with ASP.NET Core | `~/.dotnet`, on the `PATH` through `~/.profile` |
| ffmpeg, jq, Git, the linker of the AOT check and the libraries of the setup | system packages |
| The PowerShell that [tool-pins.json](../../scripts/tool-pins.json) pins as `oldest-powershell`, checked against its SHA-256. A machine that already has `pwsh` keeps its own | `/opt/microsoft/powershell/7`, linked as `/usr/local/bin/pwsh` |
| Docker Engine and the stable AzuraCast | `/var/azuracast` |
| The made-up administrator, password and key | `~/azuracast-secrets.env`, mode 0600, kept by a second run |
| The user secrets of the recorder and `AzuraCast__BaseUrl` and `AzuraCast__ApiKey` | the secrets of [tests/AzuraCast.NET.Recorder](../../tests/AzuraCast.NET.Recorder/) and `~/.profile` |

The box ends with now playing working, because the setup waits until station 1 answers it, so the [seed](095-seed-the-server.md) can start at once.

## The network

All WSL distributions share one network, so another AzuraCast or Docker Desktop already holds ports 80, 443, 2022 and 8000 and up there.
The box therefore runs Docker and the shells of its user in a network namespace of its own, `azn`, joined to the shared network by a veth pair and NAT.

- **Subnet and names:** the namespace takes the first free subnet `10.211.N.0/30` at every start, and the interfaces `aznhN` and `azncN` and its NAT rule carry the same N, so two boxes never collide.
- **Port:** AzuraCast listens on 80, 8000 and up inside the namespace, where the guides' defaults (`http://127.0.0.1/`) hold.
  Only the web port is forwarded to `127.0.0.1:<WebPort>` of the shared network, so Windows reaches the web interface and the API at `http://127.0.0.1:18080/`, for example for a browser or for a sample run from Windows.
  The stream ports of the stations are reachable inside the box only.
- **Shells:** an interactive login shell of the box user enters the namespace by itself.
  A command from Windows does not, so run it through the helper: `wsl -d azuracast-net -- azn '<command>'`.
  The shell of `root` stays outside for repairs.
- **Docker:** `dockerd` joins the namespace through `nsenter`.
  `/etc/wsl.conf` switches off the Windows `PATH`, so `docker.sh` never finds the `docker.exe` of Docker Desktop.

## When the box runs

WSL stops a distribution 15 seconds after its last WSL process ends, and services such as Docker do not keep it running ([WSL and systemd](https://learn.microsoft.com/windows/wsl/systemd#how-does-enabling-systemd-affect-wsl-architecture)).
So AzuraCast runs only while a shell of the box is open: in between, the web port of Windows answers nothing, and the next shell starts the box and AzuraCast again in about half a minute (2026-12-20).
A stop also ends the listeners of the history script, and the start of AzuraCast clears its logs, so the fixtures of the listeners and of the sync log come out empty after a stop.
Keep the box running in a spare terminal while you use the server from Windows or for a long run, such as the history script followed by the recorder within the time of its listeners, and close that terminal when you are done:

```powershell
wsl -d azuracast-net -- sleep infinity
```

`instanceIdleTimeout=-1` in the section `[general]` of `%UserProfile%\.wslconfig` switches the automatic stop off for every distribution of the machine ([settings](https://learn.microsoft.com/windows/wsl/wsl-config#wslconfig)); the script leaves that file alone.

## Check the result

Inside the box:

```bash
curl -A AzuraCast.NET http://127.0.0.1/api/status
```

The answer holds `"online":true`.
From Windows, the same address with the web port (`http://127.0.0.1:18080/api/status`) answers alike.

## Remove the box

> [!WARNING]
> This deletes the distribution for good, with its clone, its Docker images and its key, and so every commit that you have not pushed.
> Push what you want to keep first.

```powershell
wsl --unregister azuracast-net
```

A failed run names the same command for the half-made box.

## Related

- [Seed a local AzuraCast for the recording](095-seed-the-server.md) is the next step.
- [Record test fixtures](055-record-fixtures.md) describes the installation and the test data that this box makes for you.
- [Set up the development environment](005-setup.md) lists what a contributor needs.
- [Open the dev container](015-dev-container.md) brings the tools without a local AzuraCast, also on macOS and Linux.
