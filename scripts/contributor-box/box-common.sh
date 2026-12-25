#!/usr/bin/env bash
# Shared by the provisioning scripts of the contributor box: messages, the wait for Docker Engine and the way to run a command as the box user.
# A caller of as_user exports BOX_USER and BOX_NAMESPACE (yes when Docker and the shells of the user run in the namespace azn).
set -euo pipefail
shopt -s inherit_errexit

#######################################
# Prints a step of the provisioning.
# Arguments:
#   The text
# Outputs:
#   The text to standard output
#######################################
log() {
    printf '==> %s\n' "$*"
}

#######################################
# Prints an error and ends the script.
# Arguments:
#   The text
# Outputs:
#   The text to standard error
# Returns:
#   Does not return, and the script ends with 1
#######################################
die() {
    printf 'error: %s\n' "$*" >&2
    exit 1
}

#######################################
# Waits up to a minute for Docker Engine to answer, and ends the script when it does not.
# It takes the full path, because under WSL the Windows docker.exe can still be on the PATH until wsl.exe --terminate.
#######################################
wait_for_docker() {
    local _
    for _ in $(seq 1 30); do
        /usr/bin/docker info > /dev/null 2>&1 && break
        sleep 2
    done
    /usr/bin/docker info > /dev/null 2>&1 || die "Docker Engine does not answer"
}

#######################################
# Runs a command as the box user in a login shell, in the namespace azn when the box has one.
# Globals:
#   BOX_USER
#   BOX_NAMESPACE
# Arguments:
#   The command and its arguments
# Returns:
#   The exit code of the command
#######################################
as_user() {
    : "${BOX_USER:?}" "${BOX_NAMESPACE:?}"
    local command
    command=$(printf '%q ' "$@")
    if [[ "${BOX_NAMESPACE}" == yes ]]; then
        azn "${command}"
    else
        sudo -u "${BOX_USER}" -H bash -lc "${command}"
    fi
}
