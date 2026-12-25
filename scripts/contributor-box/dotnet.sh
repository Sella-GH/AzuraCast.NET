#!/usr/bin/env bash
# Installs .NET for the current user in ~/.dotnet: the SDK that a global.json names and the .NET 10 runtime of the tests, as docs/200-development/005-setup.md asks.
# Argument 1 is the folder of the global.json.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"

global_json="$1/global.json"
dotnet_root="${HOME}/.dotnet"

log "Installing .NET"
installer=$(mktemp)
trap 'rm -f -- "${installer}"' EXIT
# The installer has neither a version nor a checksum, because Microsoft replaces the file at this address
curl -fsSL https://dot.net/v1/dotnet-install.sh -o "${installer}"
bash "${installer}" --jsonfile "${global_json}" --install-dir "${dotnet_root}" > /dev/null
# The runtime of ASP.NET Core brings the base runtime, and the documentation tests on net10.0 need both
bash "${installer}" --channel 10.0 --runtime aspnetcore --install-dir "${dotnet_root}" > /dev/null
# The shell that reads ~/.profile expands the variables (2026-12-23)
# shellcheck disable=SC2016
grep -q DOTNET_ROOT "${HOME}/.profile" || printf '\nexport DOTNET_ROOT="$HOME/.dotnet"\nexport PATH="$HOME/.dotnet:$HOME/.dotnet/tools:$PATH"\n' >> "${HOME}/.profile"
