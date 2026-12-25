#!/usr/bin/env bash
# Installs the tools that docs/200-development/005-setup.md asks for except the GitHub CLI, the linker of the AOT check among them, and the PowerShell that scripts/tool-pins.json pins.
# The arguments name further packages.
set -euo pipefail
shopt -s inherit_errexit
. "$(dirname "$0")/box-common.sh"
export DEBIAN_FRONTEND=noninteractive

log "Installing the packages"
apt-get -qq update
apt-get -qq install -y --no-install-recommends \
    ca-certificates \
    clang \
    curl \
    git \
    jq \
    libicu-dev \
    openssl \
    sudo \
    zlib1g-dev \
    "$@" > /dev/null

if command -v pwsh > /dev/null; then
    exit 0
fi

log "Installing PowerShell"
machine=$(uname -m)
case "${machine}" in
    x86_64) platform=linux-x64 ;;
    aarch64) platform=linux-arm64 ;;
    *) die "PowerShell has no release for ${machine}" ;;
esac
pins="$(dirname "$0")/../tool-pins.json"
# The name of the archive and the tag hold {0} in place of the version
version=$(jq -er '."oldest-powershell".version' "${pins}")
tag=$(jq -er --arg version "${version}" '."oldest-powershell".tag | sub("\\{0\\}"; $version)' "${pins}")
name=$(jq -er --arg platform "${platform}" --arg version "${version}" \
    '."oldest-powershell".archives[$platform].name | sub("\\{0\\}"; $version)' "${pins}")
checksum=$(jq -er --arg platform "${platform}" '."oldest-powershell".archives[$platform].sha256' "${pins}")
archive=$(mktemp)
trap 'rm -f -- "${archive}"' EXIT
curl -fsSL "https://github.com/PowerShell/PowerShell/releases/download/${tag}/${name}" -o "${archive}"
printf '%s  %s\n' "${checksum}" "${archive}" | sha256sum --check --quiet || die "The checksum of ${name} is not the one in tool-pins.json"
mkdir -p /opt/microsoft/powershell/7
tar -xzf "${archive}" -C /opt/microsoft/powershell/7
chmod +x /opt/microsoft/powershell/7/pwsh
ln -sf /opt/microsoft/powershell/7/pwsh /usr/local/bin/pwsh
