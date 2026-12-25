#!/usr/bin/env bash
# Provisions an Ubuntu 26.04 machine as a contributor box: the tools, a clone of the repository and a local AzuraCast with test data, ready for docs/200-development/095-seed-the-server.md.
# Run it as root.
# Under WSL, New-ContributorBox.ps1 runs the stage system, terminates the distribution so that /etc/wsl.conf applies, and then runs the stage user.
set -euo pipefail
shopt -s inherit_errexit

usage() {
    cat << 'TEXT'
Usage: provision.sh [--user NAME] [--repository URL] [--web-port PORT] [--wsl] [--stage system|user|all]

  --user        The box user, created when missing. Default: contrib.
  --repository  The repository to clone. Default: https://github.com/Sella-GH/AzuraCast.NET.git
  --web-port    Under --wsl, the port on 127.0.0.1 that forwards the AzuraCast web port. Default: 18080.
  --wsl         The machine is a WSL distribution: own network namespace, forward and /etc/wsl.conf.
  --stage       system installs the machine, user sets up the box user, all does both. Default: all.
TEXT
}

# Ends the script because of a wrong call
refuse() {
    printf 'error: %s\n' "$*" >&2
    exit 2
}

BOX_USER=contrib
BOX_REPOSITORY=https://github.com/Sella-GH/AzuraCast.NET.git
BOX_WEB_PORT=18080
BOX_NAMESPACE=no
stage=all
while (( $# > 0 )); do
    case "$1" in
        --user) BOX_USER=${2:?}; shift 2 ;;
        --repository) BOX_REPOSITORY=${2:?}; shift 2 ;;
        --web-port) BOX_WEB_PORT=${2:?}; shift 2 ;;
        --wsl) BOX_NAMESPACE=yes; shift ;;
        --stage) stage=${2:?}; shift 2 ;;
        -h | --help) usage; exit 0 ;;
        *) usage >&2; exit 2 ;;
    esac
done
export BOX_USER BOX_REPOSITORY BOX_WEB_PORT BOX_NAMESPACE

folder=$(dirname "$0")
directory=$(cd "${folder}" && pwd)
. "${directory}/box-common.sh"

[[ "${BOX_USER}" =~ ^[a-z_][a-z0-9_-]{0,31}$ ]] || refuse "Invalid user name: ${BOX_USER}"
[[ "${BOX_USER}" != root ]] || refuse "The box user cannot be root, whose shells stay outside the namespace of the box"
if [[ ! "${BOX_WEB_PORT}" =~ ^[1-9][0-9]{3,4}$ ]] || (( BOX_WEB_PORT < 1024 || BOX_WEB_PORT > 65535 )); then
    refuse "The web port must be between 1024 and 65535"
fi
case "${stage}" in system | user | all) ;; *) refuse "Invalid stage: ${stage}" ;; esac
user_id=$(id -u)
(( user_id == 0 )) || refuse "Run as root, for example with sudo"

if [[ "${stage}" != user ]]; then
    # ShellCheck would read this file on Linux and miss it on Windows (2026-12-23)
    # shellcheck source=/dev/null
    . /etc/os-release
    [[ "${VERSION_ID:-}" == 26.04 ]] || log "Warning: this is Ubuntu ${VERSION_ID:-unknown}, the box is made for 26.04"
    bash "${directory}/10-user.sh"
    if [[ "${BOX_NAMESPACE}" == yes ]]; then
        bash "${directory}/20-wsl-config.sh"
    fi
    # ffmpeg makes seed tracks like the committed ones (docs/200-development/095-seed-the-server.md)
    bash "${directory}/30-packages.sh" ffmpeg
    if [[ "${BOX_NAMESPACE}" == yes ]]; then
        bash "${directory}/40-network.sh"
    fi
    bash "${directory}/50-docker.sh"
fi

if [[ "${stage}" != system ]]; then
    # After wsl.exe --terminate, systemd needs a moment to start Docker
    wait_for_docker
    # The box user may not read the folder of this script, such as a clone under /root
    staged=/usr/local/lib/contributor-box
    if [[ "${directory}" != "${staged}" ]]; then
        rm -rf -- "${staged}"
        install -d -m 755 "${staged}"
        install -m 644 "${directory}"/*.sh "${staged}"/
    fi
    as_user bash "${staged}/60-dotnet-repository.sh" "${BOX_REPOSITORY}"
    as_user bash "${staged}/70-azuracast.sh"
    as_user bash "${staged}/80-test-data.sh"
    log "The box is ready. Next step: docs/200-development/095-seed-the-server.md"
fi
