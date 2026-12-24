# The dev container: the tools of docs/200-development/005-setup.md, installed with the scripts of the contributor box.
FROM mcr.microsoft.com/devcontainers/base:ubuntu26.04

COPY scripts/contributor-box/box-common.sh scripts/contributor-box/30-packages.sh /usr/local/lib/contributor-box/
# The gh of Ubuntu lacks options that the handbook uses, so it comes from the repository of the GitHub CLI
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
