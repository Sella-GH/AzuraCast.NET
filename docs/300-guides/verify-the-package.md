---
title: Verify the package
type: guide
summary: Prove that a package was built by the release workflow of this repository, and read the list of its dependencies from the SBOM.
audience: [agent, human]
covers: [.github/workflows/release.yml, src/AzuraCast.NET/AzuraCast.NET.csproj]
last_reviewed: 2026-12-30
status: current
---

# Verify the package

Every release comes with a signed record of where it was built, and with a list of its dependencies.
You can check both when your project has to prove where its packages come from.

## Check the origin

Download the package from the GitHub release with the [GitHub CLI](https://cli.github.com/), and verify it:

```bash
gh release download v<version> --repo Sella-GH/AzuraCast.NET --pattern "AzuraCast.NET.*"
gh attestation verify AzuraCast.NET.<version>.nupkg --repo Sella-GH/AzuraCast.NET --signer-workflow Sella-GH/AzuraCast.NET/.github/workflows/release.yml
```

The command succeeds only for a file that the [release workflow](https://github.com/Sella-GH/AzuraCast.NET/blob/main/.github/workflows/release.yml) of this repository built, and that nobody changed since.
The symbol package `AzuraCast.NET.<version>.snupkg` works the same way.

Do not use the file from nuget.org for this.
nuget.org adds its own signature to every package, so the check fails there.

## Read the SBOM

The SBOM (software bill of materials) lists every dependency, in the format [CycloneDX](https://cyclonedx.org/) that vulnerability scanners read:

# [From the package](#tab/package)

```bash
unzip -p AzuraCast.NET.<version>.nupkg sbom/AzuraCast.NET.cdx.json
```

# [From the NuGet cache](#tab/cache)

```bash
cat ~/.nuget/packages/azuracast.net/<version>/sbom/AzuraCast.NET.cdx.json
```

---

The package of nuget.org holds the same list.
One list covers .NET 10 and .NET 11, so a dependency can appear twice with different versions.
A component with the scope `excluded` was only used for the build, or is a part of .NET 11 itself.
Your own project can restore newer versions than the ones in the list.
