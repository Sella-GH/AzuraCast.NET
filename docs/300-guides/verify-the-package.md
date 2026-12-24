---
title: Verify the package and read its SBOM
type: guide
summary: Check that a package was built by the release workflow of this repository from a commit you can read, and list the packages that the library depends on from the SBOM inside it.
audience: [agent, human]
covers: [.github/workflows/release.yml, src/AzuraCast.NET/AzuraCast.NET.csproj]
last_reviewed: 2026-12-24
status: current
---

# Verify the package and read its SBOM

Each release attests where its package was built, and the package carries an SBOM (software bill of materials), the list of the packages that the library depends on.
Use this guide when your project has to prove where a dependency comes from or what it brings along.

Not in force yet (the first release): no release exists, so until then only the SBOM of a package that you pack yourself can be read.

## Before you start

- The [GitHub CLI](https://cli.github.com/), signed in with any GitHub account, for the provenance.
- The version to check, such as the one in your project file.

## Steps

### Download the package from the GitHub release

Take the files from the GitHub release and not from nuget.org.
nuget.org adds its own signature to each `.nupkg`, so the hash of its copy differs from the attested one and the check of the next step fails on it.

```bash
gh release download v<version> --repo Sella-GH/AzuraCast.NET --pattern "AzuraCast.NET.*"
```

### Verify the provenance

Check each file against the attestation of the release:

```bash
gh attestation verify AzuraCast.NET.<version>.nupkg --repo Sella-GH/AzuraCast.NET --signer-workflow Sella-GH/AzuraCast.NET/.github/workflows/release.yml
gh attestation verify AzuraCast.NET.<version>.snupkg --repo Sella-GH/AzuraCast.NET --signer-workflow Sella-GH/AzuraCast.NET/.github/workflows/release.yml
```

A file that passes was attested by the [release workflow](https://github.com/Sella-GH/AzuraCast.NET/blob/main/.github/workflows/release.yml) of this repository and has not changed since.
A file that was changed, or that comes from somewhere else, fails with a nonzero exit code.

### Read the SBOM

The SBOM is the file `sbom/AzuraCast.NET.cdx.json` of the `.nupkg`, in the JSON form of [CycloneDX](https://cyclonedx.org/) 1.7, which vulnerability scanners read:

```bash
unzip -p AzuraCast.NET.<version>.nupkg sbom/AzuraCast.NET.cdx.json
```

The copy from nuget.org holds the same file, and NuGet unpacks it into the package cache of your machine, below `azuracast.net/<version>/sbom/`.

- One list covers both frameworks, so a package can appear with one version for net10.0 and another for net11.0.
- A component with the scope `excluded` is not a dependency of the library at run time: an analyser or another package of the build, or a package that the framework replaces on net11.0.
- The versions are the ones that the library was built with, and your project can restore newer ones.

## Check the result

Both `gh attestation verify` commands end with exit code 0, and the `metadata.component` of the SBOM names `AzuraCast.NET` and the version you downloaded.

## Related

- [Connect to an AzuraCast installation](connect-to-an-installation.md)
- [Releases and backports](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/500-operations/025-releases.md) describes how a release is made.
