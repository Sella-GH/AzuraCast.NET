---
title: The API of the library
type: rules
summary: Which .NET versions the library and the samples target, and which changes of the public API are allowed before the first release and within one AzuraCast version after it.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCast.NET.csproj, src/AzuraCast.NET/IAzuraCastConnectionResolver.cs, samples/*/*.csproj]
last_reviewed: 2026-12-24
status: current
---

# The API of the library

These rules complete the [C# rules for published libraries](130-csharp-libraries.md).

## Target frameworks

1. **The library targets every major version of .NET that Microsoft still supports,** which today are net10.0 and net11.0, and the samples target net11.0.
   [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) lists the frameworks.
2. **A new major version is added when it is supported,** so that a consumer on it gets the matching line of `Microsoft.Extensions`, and one that has left support is dropped.
   The [move to the next major version](155-dotnet-major-move-of-the-library.md) describes both.
3. **The public API is the same on every target framework,** so one package holds them all, and the tests follow the [general rule](130-csharp-libraries.md#target-frameworks).

## Compatibility

Not in force yet (the first published package): until then the public API changes freely, because no consumer depends on it, and there is no compatibility check, no deprecation step and no change of the version for it.
From the first release on these rules apply, and the pull request of that release removes this paragraph and replaces the hard rule on the missing promise in [AGENTS.md](../../AGENTS.md) with the rule **Within one AzuraCast version nothing breaks**.

1. **Within one AzuraCast version nothing breaks.**
   In the releases `<x.y.z>`, `<x.y.z>.1` and so on no public type or member is removed.
   No signature, nullability, default value or target framework changes in a way that breaks a caller, because the fourth number promises a fix of the wrapper only ([the version scheme](../500-operations/025-releases.md#the-version-scheme)).
2. **A new member of a public interface breaks nothing in this sense.**
   Every caller keeps working, and a missing operation need not wait for the next AzuraCast version.
   Only a class that implements the interface itself, such as a fake in a test, has to add the member, so the changelog lists it under `### Added` with the name of the interface.
3. **[IAzuraCastConnectionResolver](../../src/AzuraCast.NET/IAzuraCastConnectionResolver.cs) is the exception,** because an application implements it in production.
   A new member without a default implementation is a breaking change there.
4. **The version that [may carry a breaking change](130-csharp-libraries.md#compatibility) is the next AzuraCast version,** and the change is listed under `### Breaking` in the section of that version in [CHANGELOG.md](../../CHANGELOG.md).

## The changelog before the first release

**Until the first release the only entry of [CHANGELOG.md](../../CHANGELOG.md) is the first release itself,** because nothing is released that a consumer could compare with.
From then on a change that a consumer notices gets an entry under `## [Unreleased]`.
