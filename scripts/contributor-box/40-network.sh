#!/usr/bin/env bash
# Gives the box its own network namespace azn and forwards the AzuraCast web port to the shared WSL network.
# All WSL distributions share one network, so another AzuraCast or Docker Desktop already holds ports 80, 443, 2022 and 8000 and up.
# Docker and the shells of the box user therefore run in the namespace, and only the web port is forwarded to 127.0.0.1.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"
export DEBIAN_FRONTEND=noninteractive
: "${BOX_USER:?}" "${BOX_WEB_PORT:?}"

if ! systemctl is-active --quiet azn-web-forward.service; then
    # A statement of its own, because a failed ss inside a condition reads like a free port
    listeners=$(ss -ltnH "sport = :${BOX_WEB_PORT}") || die "ss could not list the ports of the WSL network"
    [[ -z "${listeners}" ]] || die "Port ${BOX_WEB_PORT} is taken in the WSL network. Choose another web port."
fi

log "Installing the network tools"
apt-get -qq install -y iproute2 iptables socat > /dev/null

log "Writing the namespace and the forward"
mkdir -p /etc/netns/azn /etc/azn
printf 'AZN_WEB_PORT=%s\n' "${BOX_WEB_PORT}" > /etc/azn/box.env

# The subnet, the interface names and the NAT rule are claimed at every start, because the network is shared with the other boxes.
cat > /usr/local/sbin/azn-netns <<'SCRIPT'
#!/usr/bin/env bash
set -euo pipefail
shopt -s inherit_errexit
state=/run/azn

case "$1" in
    up)
        [[ -e /run/netns/azn ]] && exit 0
        # ip netns exec puts this file in place of /etc/resolv.conf, and a name server on 127.0.0.0/8, such as the stub of systemd-resolved, is out of reach from the namespace
        grep -h '^nameserver' /etc/resolv.conf /run/systemd/resolve/resolv.conf 2> /dev/null \
            | awk '$2 !~ /^127\./ && $2 !~ /:/ && !seen[$2]++' > /etc/netns/azn/resolv.conf || true
        if [[ ! -s /etc/netns/azn/resolv.conf ]]; then
            printf 'No IPv4 name server outside 127.0.0.0/8 in /etc/resolv.conf or /run/systemd/resolve/resolv.conf\n' >&2
            exit 1
        fi
        ip netns add azn
        n=0
        while (( n <= 255 )); do
            net="10.211.${n}"
            routes=$(ip -4 route show)
            addresses=$(ip -4 addr show)
            if ! grep -q "^${net}\." <<< "${routes}" && ! grep -q "inet ${net}\." <<< "${addresses}" \
                && ip link add "aznh${n}" type veth peer name "aznc${n}" 2> /dev/null; then
                break
            fi
            n=$((n + 1))
        done
        if (( n > 255 )); then
            ip netns del azn
            printf 'No free 10.211.N.0/30 subnet\n' >&2
            exit 1
        fi
        ip link set "aznc${n}" netns azn
        ip addr add "${net}.1/30" dev "aznh${n}"
        ip link set "aznh${n}" up
        ip netns exec azn ip link set lo up
        ip netns exec azn ip addr add "${net}.2/30" dev "aznc${n}"
        ip netns exec azn ip link set "aznc${n}" up
        ip netns exec azn ip route add default via "${net}.1"
        sysctl -qw net.ipv4.ip_forward=1
        # A box that WSL stopped leaves its rule in the shared network, and the next start may claim the same subnet
        iptables -t nat -C POSTROUTING -s "${net}.0/30" -j MASQUERADE 2> /dev/null || iptables -t nat -A POSTROUTING -s "${net}.0/30" -j MASQUERADE
        # Docker Engine in another distribution sets the policy of FORWARD in the shared network to DROP
        iptables -C FORWARD -i "aznh${n}" -j ACCEPT 2> /dev/null || iptables -I FORWARD -i "aznh${n}" -j ACCEPT
        iptables -C FORWARD -o "aznh${n}" -m conntrack --ctstate RELATED,ESTABLISHED -j ACCEPT 2> /dev/null \
            || iptables -I FORWARD -o "aznh${n}" -m conntrack --ctstate RELATED,ESTABLISHED -j ACCEPT
        mkdir -p "${state}"
        printf '%s\n' "${n}" > "${state}/index"
        printf '%s\n' "${net}.2" > "${state}/address"
        ;;
    down)
        if [[ -e "${state}/index" ]]; then
            n=$(< "${state}/index")
            iptables -t nat -D POSTROUTING -s "10.211.${n}.0/30" -j MASQUERADE || true
            iptables -D FORWARD -i "aznh${n}" -j ACCEPT || true
            iptables -D FORWARD -o "aznh${n}" -m conntrack --ctstate RELATED,ESTABLISHED -j ACCEPT || true
            ip link del "aznh${n}" || true
        fi
        ip netns del azn || true
        rm -rf -- "${state}"
        ;;
    *)
        printf 'Usage: azn-netns up|down\n' >&2
        exit 2
        ;;
esac
SCRIPT
chmod +x /usr/local/sbin/azn-netns

cat > /usr/local/sbin/azn-forward <<'SCRIPT'
#!/usr/bin/env bash
set -euo pipefail
shopt -s inherit_errexit
: "${AZN_WEB_PORT:?}"
address=$(< /run/azn/address)
exec /usr/bin/socat "TCP-LISTEN:${AZN_WEB_PORT},bind=127.0.0.1,fork,reuseaddr" "TCP:${address}:80"
SCRIPT
chmod +x /usr/local/sbin/azn-forward

cat > /etc/systemd/system/azn-netns.service <<'UNIT'
[Unit]
Description=Network namespace azn of the contributor box
Before=docker.service

[Service]
Type=oneshot
RemainAfterExit=yes
ExecStart=/usr/local/sbin/azn-netns up
ExecStop=/usr/local/sbin/azn-netns down

[Install]
WantedBy=multi-user.target
UNIT

cat > /etc/systemd/system/azn-web-forward.service <<'UNIT'
[Unit]
Description=Forward of the AzuraCast web port of the namespace azn
Requires=azn-netns.service
After=azn-netns.service

[Service]
EnvironmentFile=/etc/azn/box.env
ExecStart=/usr/local/sbin/azn-forward
Restart=always
RestartSec=5

[Install]
WantedBy=multi-user.target
UNIT

# For scripted calls, such as wsl.exe -d <name> -- azn '<command>'
cat > /usr/local/bin/azn <<HELPER
#!/usr/bin/env bash
set -euo pipefail
shopt -s inherit_errexit
exec sudo ip netns exec azn sudo -u ${BOX_USER} -H env AZN_NETNS=1 bash -lc "\$*"
HELPER
chmod +x /usr/local/bin/azn

# Interactive login shells of the box user land in the namespace, root stays outside for repairs
cat > /etc/profile.d/azn-netns.sh <<'PROFILE'
case $- in
    *i*)
        if [ -z "${AZN_NETNS:-}" ] && [ "$(id -u)" != 0 ] && [ -e /run/netns/azn ]; then
            exec sudo ip netns exec azn sudo -u "$(id -un)" -H env AZN_NETNS=1 "${SHELL:-/bin/bash}" -l
        fi
        ;;
esac
PROFILE

systemctl daemon-reload
systemctl enable -q --now azn-netns.service azn-web-forward.service
