#!/usr/bin/env bash
# Creates the box user with passwordless sudo, because the box is a throwaway.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"
: "${BOX_USER:?}"

if ! id "${BOX_USER}" > /dev/null 2>&1; then
    log "Creating the user ${BOX_USER}"
    useradd --create-home --shell /bin/bash "${BOX_USER}"
fi

sudoers="/etc/sudoers.d/90-contributor-box"
printf '%s ALL=(ALL) NOPASSWD:ALL\n' "${BOX_USER}" > "${sudoers}.new"
chmod 0440 "${sudoers}.new"
visudo -cf "${sudoers}.new" > /dev/null || die "The sudoers entry of ${BOX_USER} is invalid"
mv -- "${sudoers}.new" "${sudoers}"
