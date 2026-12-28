---
title: Build the API reference site
type: guide
summary: Generate the DocFX site from docs/site/, with the package readme as its home page, the guides and the API reference of the library, and view it in a browser.
audience: [agent, human]
covers: [docs/site/**, .config/dotnet-tools.json, .github/workflows/site.yml]
last_reviewed: 2026-12-24
status: current
---

# Build the API reference site

The DocFX site in [docs/site/](../site/) shows the package readme [src/AzuraCast.NET/README.md](../../src/AzuraCast.NET/README.md) as its home page, the guides of [docs/300-guides/](../300-guides/) under `guides/`, and the API reference generated from the XML documentation comments of [src/AzuraCast.NET/](../../src/AzuraCast.NET/).
Use this guide to check how a change to a guide, the readme or the public API reads before it is merged.
The [site workflow](../../.github/workflows/site.yml) builds the site with the same steps and publishes it to GitHub Pages with each release of the newest release branch ([releases runbook](../500-operations/025-releases.md#publish-the-site-again)).

## Before you start

- Install the .NET SDK that builds the solution ([setup](005-setup.md)).
- Restore the local tools once per clone; DocFX is pinned in [.config/dotnet-tools.json](../../.config/dotnet-tools.json), so every machine builds with the same version:

  ```bash
  dotnet tool restore
  ```

## Steps

### Build the library

Build the library in Release, because DocFX loads the repository's analyser from `artifacts/bin/` and warns when it is missing:

```bash
dotnet build src/AzuraCast.NET/AzuraCast.NET.csproj -c Release
```

### Delete the earlier metadata

Delete the YAML files of an earlier run, because the build reads every `api/**.yml` and would still show types that no longer exist:

```bash
rm -f docs/site/api/*.yml docs/site/api/.manifest
```

### Generate the metadata

From the repository root, generate the metadata; DocFX compiles the library for net11.0 and writes YAML files to [docs/site/api/](../site/api/):

```bash
dotnet docfx metadata docs/site/docfx.json --warningsAsErrors
```

### Build the site

Build the site into `docs/site/_site/`:

```bash
dotnet docfx build docs/site/docfx.json --warningsAsErrors
```

### Serve the site

Serve it, and open `http://localhost:8080` in a browser; Ctrl+C stops the server:

```bash
dotnet docfx serve docs/site/_site
```

`--serve` on the command of [Build the site](#build-the-site) serves as well, but then the build prints no `Build succeeded` and no warning count before it serves.

## Check the result

Both commands end with `Build succeeded`, `0 warning(s)` and `0 error(s)`; a warning fails them, as it fails the part `site` of the [local check](../500-operations/005-ci.md#the-local-check), which runs the same commands.
The generated YAML files and `_site/` are ignored by Git, so `git status` shows no change after a build.

A relative link from a guide to a document that the site does not build fails the build ([links](../000-handbook/035-guides-and-the-site.md#links)).
An xref link with a wrong uid fails it too, and the right uid is the one that `dotnet docfx metadata` writes into [docs/site/api/](../site/api/).

## Related

- [docfx.json](../site/docfx.json) sets the source project, the target framework of the metadata and the pages of the site.
  The site shows [icon.svg](../site/icon.svg), an open book, as its logo and its favicon, because the package has no icon of its own.
  `_appLogoPath` and `_appFaviconPath` name it, and the `resource` entry of the `build` section copies it.
  It is not called `logo.svg`, because the template writes a file of that name.
  `_lang` sets British English as the language of each page, which a screen reader and a search engine read.
- [toc.yml](../site/toc.yml) lists the guides in the groups Get started, Everyday tasks and Publish and troubleshoot, and the reference in the navigation; add a new guide to its group there.
- The reference shows net11.0 only, and the net10.0 assembly has the same public API.
- [Guides and the site](../000-handbook/035-guides-and-the-site.md) holds the rules for writing a guide, such as its links, alerts and tabs.
