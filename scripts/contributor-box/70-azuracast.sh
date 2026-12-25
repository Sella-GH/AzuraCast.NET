#!/usr/bin/env bash
# Runs as the box user: installs the stable AzuraCast with docker.sh and waits until its API answers (the step "Install AzuraCast with Docker" of docs/200-development/055-record-fixtures.md).
# Every question of docker.sh gets its default, because stdin is closed.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"

sudo mkdir -p /var/azuracast
user=$(id -un)
sudo chown "${user}:" /var/azuracast
cd /var/azuracast

# The container and not docker-compose.yml, which docker.sh writes before the pull: a run after a broken pull must install again
running=$(docker ps -q --filter 'name=^azuracast$')
if [[ -z "${running}" ]]; then
    log "Installing AzuraCast, which pulls about 3 GB"
    curl -fsSL https://raw.githubusercontent.com/AzuraCast/AzuraCast/stable/docker.sh -o docker.sh
    chmod a+x docker.sh
    ./docker.sh setup-release stable < /dev/null
    # The install passes --defaults to azuracast:setup, which AzuraCast 0.24.3 rejects, and then starts the containers anyway.
    # The load of the test data runs the setup.
    ./docker.sh install --defaults < /dev/null || log "docker.sh install exited with $?, the containers are checked next"
fi

log "Waiting for the API"
for _ in $(seq 1 60); do
    if curl -fsS -A AzuraCast.NET http://127.0.0.1/api/status 2> /dev/null | jq -e '.online' > /dev/null 2>&1; then
        exit 0
    fi
    sleep 5
done
die "AzuraCast did not answer at http://127.0.0.1/api/status within 5 minutes"
