#!/usr/bin/env bash
# Writes /etc/wsl.conf: systemd on, the box user as the default user, and no Windows PATH.
# With the Windows PATH, docker.sh would find the docker.exe of Docker Desktop and install into its engine.
# The settings apply after wsl.exe --terminate.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"
: "${BOX_USER:?}"

log "Writing /etc/wsl.conf"
cat > /etc/wsl.conf << CONF
[boot]
systemd=true

[user]
default=${BOX_USER}

[interop]
appendWindowsPath=false
CONF
