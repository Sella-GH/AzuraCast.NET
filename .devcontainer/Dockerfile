# syntax=docker/dockerfile:1
# The dev container: the tools of docs/200-development/005-setup.md, installed with the scripts of the contributor box.
FROM mcr.microsoft.com/devcontainers/base:ubuntu26.04@sha256:e15941f70f26542ef9b0ef4bb64f88b8ecdfe8c3372e730ab6e405792805e742

COPY scripts/contributor-box/box-common.sh scripts/contributor-box/30-packages.sh /usr/local/lib/contributor-box/
# 30-packages.sh reads the pin of PowerShell in the folder above its own, as in the repository
COPY scripts/tool-pins.json /usr/local/lib/
# The gh of Ubuntu lacks options that the handbook uses, so it comes from the repository of the GitHub CLI.
# The key ring has neither a version nor a checksum, because GitHub replaces the file at this address when a key changes.
RUN curl -fsSL https://cli.github.com/packages/githubcli-archive-keyring.gpg -o /usr/share/keyrings/githubcli-archive-keyring.gpg \
    && echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/githubcli-archive-keyring.gpg] https://cli.github.com/packages stable main" > /etc/apt/sources.list.d/github-cli.list \
    && bash /usr/local/lib/contributor-box/30-packages.sh gh \
    && rm -rf /var/lib/apt/lists/*

USER vscode
COPY global.json scripts/contributor-box/dotnet.sh /usr/local/lib/contributor-box/
RUN bash /usr/local/lib/contributor-box/dotnet.sh /usr/local/lib/contributor-box
# A command that no login shell starts, such as the lifecycle commands, reads no ~/.profile
ENV DOTNET_ROOT=/home/vscode/.dotnet
ENV PATH=/home/vscode/.dotnet:/home/vscode/.dotnet/tools:$PATH
