#!/usr/bin/env bash
# Runs as the box user: clones the repository, installs .NET with dotnet.sh and restores the solution, as docs/200-development/005-setup.md asks.
# Argument 1 is the URL or the path of the repository to clone.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"

repository=$1

clone="${HOME}/src/AzuraCast.NET"
if [[ ! -d "${clone}/.git" ]]; then
    log "Cloning the repository"
    mkdir -p "${HOME}/src"
    # Nobody is signed in to a Git host in the box, so a repository that needs a sign-in fails at once instead of waiting for a user name
    GIT_TERMINAL_PROMPT=0 git clone -q "${repository}" "${clone}" \
        || die "Could not clone ${repository} without a sign-in. For a private repository, pass the path of a local clone: -Repository of New-ContributorBox.ps1 (such as /mnt/s/src/Sella-GH/AzuraCast.NET) or --repository of provision.sh"
fi

bash "$(dirname "$0")/dotnet.sh" "${clone}"
export DOTNET_ROOT="${HOME}/.dotnet"
export PATH="${DOTNET_ROOT}:${DOTNET_ROOT}/tools:${PATH}"

cd "${clone}"
git config core.hooksPath .githooks
log "Restoring the solution"
dotnet restore AzuraCast.NET.slnx > /dev/null
