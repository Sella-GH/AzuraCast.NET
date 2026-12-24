#!/bin/bash
# Installs the tools that docs/200-development/005-setup.md asks for except the GitHub CLI, the linker of the AOT check among them, and PowerShell 7 from its GitHub release.
# The arguments name further packages.
set -euo pipefail
. "$(dirname "$0")/box-common.sh"
export DEBIAN_FRONTEND=noninteractive

log "Installing the packages"
apt-get -qq update
apt-get -qq install -y ca-certificates clang curl git jq libicu-dev openssl sudo zlib1g-dev "$@" > /dev/null

if command -v pwsh > /dev/null; then
    exit 0
fi

log "Installing PowerShell"
case "$(uname -m)" in
    x86_64) architecture=x64 ;;
    aarch64) architecture=arm64 ;;
    *) die "PowerShell has no release for $(uname -m)" ;;
esac
tag=$(curl -fsSL https://api.github.com/repos/PowerShell/PowerShell/releases/latest | jq -r .tag_name)
archive=$(mktemp)
curl -fsSL "https://github.com/PowerShell/PowerShell/releases/download/$tag/powershell-${tag#v}-linux-$architecture.tar.gz" -o "$archive"
mkdir -p /opt/microsoft/powershell/7
tar -xzf "$archive" -C /opt/microsoft/powershell/7
rm -f "$archive"
chmod +x /opt/microsoft/powershell/7/pwsh
ln -sf /opt/microsoft/powershell/7/pwsh /usr/local/bin/pwsh
