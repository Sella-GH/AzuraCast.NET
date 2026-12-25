#!/usr/bin/env bash
# Runs as the box user: loads the test data with a made-up admin and key, stores the key for the recorder and checks it (the steps "Load the test data" and "Store the base URL and the key" of docs/200-development/055-record-fixtures.md).
# The values stay in ~/azuracast-secrets.env, outside the clone, and no output holds them.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"

secrets="${HOME}/azuracast-secrets.env"
if [[ ! -f "${secrets}" ]]; then
    (
        umask 077
        # Statements of their own, because a failed command inside an argument does not end the script
        password=$(openssl rand -hex 16)
        key_id=$(openssl rand -hex 8)
        key_secret=$(openssl rand -hex 16)
        {
            printf 'INIT_ADMIN_EMAIL=admin@example.com\n'
            printf 'INIT_ADMIN_PASSWORD=%s\n' "${password}"
            printf 'INIT_ADMIN_API_KEY=%s:%s\n' "${key_id}" "${key_secret}"
        } > "${secrets}"
    )
fi
# The file exists only on the box (2026-12-23)
# shellcheck source=/dev/null
. "${secrets}"
: "${INIT_ADMIN_EMAIL:?}" "${INIT_ADMIN_PASSWORD:?}" "${INIT_ADMIN_API_KEY:?}"

log "Loading the test data"
if ! output=$(docker exec --env INIT_ADMIN_EMAIL="${INIT_ADMIN_EMAIL}" \
    --env INIT_ADMIN_PASSWORD="${INIT_ADMIN_PASSWORD}" --env INIT_ADMIN_API_KEY="${INIT_ADMIN_API_KEY}" \
    azuracast azuracast_cli azuracast:setup --load-fixtures < /dev/null 2>&1); then
    printf '%s\n' "${output}" | tail -20 >&2
    die "The load of the test data failed"
fi

log "Storing the key for the recorder"
export DOTNET_ROOT="${HOME}/.dotnet"
export PATH="${DOTNET_ROOT}:${PATH}"
cd "${HOME}/src/AzuraCast.NET"
dotnet user-secrets set "AzuraCast:BaseUrl" "http://127.0.0.1/" --project tests/AzuraCast.NET.Recorder > /dev/null
dotnet user-secrets set "AzuraCast:ApiKey" "${INIT_ADMIN_API_KEY}" --project tests/AzuraCast.NET.Recorder > /dev/null
# The shell that reads ~/.profile expands the variables (2026-12-23)
# shellcheck disable=SC2016
grep -q AzuraCast__ApiKey "${HOME}/.profile" || printf '\n. "$HOME/azuracast-secrets.env"\nexport AzuraCast__BaseUrl=http://127.0.0.1/\nexport AzuraCast__ApiKey="$INIT_ADMIN_API_KEY"\n' >> "${HOME}/.profile"

log "Waiting for now playing"
ready=no
for _ in $(seq 1 60); do
    if curl -fsS -o /dev/null -A AzuraCast.NET http://127.0.0.1/api/nowplaying/1 2> /dev/null; then
        ready=yes
        break
    fi
    sleep 5
done
[[ "${ready}" == yes ]] || die "Now playing does not work after 5 minutes: /api/nowplaying/1 must answer 200"

# With AzuraCast 0.24.1 (2026-12-20) the restart of the load could fail with a supervisor fault (BAD_NAME), which left the stations stopped
log "Restarting the stations"
docker exec azuracast azuracast_cli azuracast:radio:restart < /dev/null > /dev/null
running=no
for _ in $(seq 1 24); do
    if curl -fsS -A AzuraCast.NET -H "X-API-Key: ${INIT_ADMIN_API_KEY}" \
        http://127.0.0.1/api/station/1/status 2> /dev/null \
        | jq -e '.backendRunning and .frontendRunning' > /dev/null; then
        running=yes
        break
    fi
    sleep 5
done
[[ "${running}" == yes ]] || die "Station 1 does not run after 2 minutes: /api/station/1/status must show the backend and the frontend running"

log "Checking the key"
status=$(curl -sS -o /dev/null -w '%{http_code}' -A AzuraCast.NET -H "X-API-Key: ${INIT_ADMIN_API_KEY}" http://127.0.0.1/api/admin/settings)
[[ "${status}" == 200 ]] || die "GET /api/admin/settings answered ${status}"
release=$(curl -fsS -A AzuraCast.NET -H "X-API-Key: ${INIT_ADMIN_API_KEY}" http://127.0.0.1/api/admin/updates | jq -r '.current_release')
log "AzuraCast ${release} is ready"
