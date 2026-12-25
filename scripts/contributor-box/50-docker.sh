#!/usr/bin/env bash
# Installs Docker Engine from the Docker apt repository and, in a box with the namespace azn, runs dockerd in it.
# The drop-in comes before the package, so the first start of dockerd is already in the namespace.
# It uses nsenter and not NetworkNamespacePath, which gives dockerd a private mount namespace and every container an empty root file system.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"
export DEBIAN_FRONTEND=noninteractive
: "${BOX_USER:?}" "${BOX_NAMESPACE:?}"

if [[ "${BOX_NAMESPACE}" == yes ]]; then
    mkdir -p /etc/systemd/system/docker.service.d
    cat > /etc/systemd/system/docker.service.d/netns.conf <<'CONF'
[Unit]
Requires=azn-netns.service
After=azn-netns.service

[Service]
ExecStart=
ExecStart=/usr/bin/nsenter --net=/run/netns/azn /usr/bin/dockerd -H fd:// --containerd=/run/containerd/containerd.sock
CONF
    systemctl daemon-reload
fi

log "Installing Docker Engine"
# ShellCheck would read this file on Linux and miss it on Windows (2026-12-23)
# shellcheck source=/dev/null
. /etc/os-release
: "${VERSION_CODENAME:?}"
architecture=$(dpkg --print-architecture)
install -m 0755 -d /etc/apt/keyrings
curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
chmod a+r /etc/apt/keyrings/docker.asc
printf 'deb [arch=%s signed-by=/etc/apt/keyrings/docker.asc] https://download.docker.com/linux/ubuntu %s stable\n' \
    "${architecture}" "${VERSION_CODENAME}" > /etc/apt/sources.list.d/docker.list
apt-get -qq update
apt-get -qq install -y docker-ce docker-ce-cli containerd.io docker-compose-plugin > /dev/null
usermod -aG docker "${BOX_USER}"
systemctl enable -q --now containerd.service
systemctl restart docker.socket docker.service

wait_for_docker

if [[ "${BOX_NAMESPACE}" == yes ]]; then
    pid=$(systemctl show -p MainPID --value docker.service)
    namespace=$(ip netns identify "${pid}")
    [[ "${namespace}" == azn ]] || die "dockerd does not run in the namespace azn"
fi
