---
title: The API of the library
type: rules
summary: Which .NET versions the library and the samples target, which changes of the public API are allowed within one AzuraCast version, and why a second registration of a name fails.
audience: [agent, human]
covers: [src/AzuraCast.NET/AzuraCast.NET.csproj, src/AzuraCast.NET/IAzuraCastConnectionResolver.cs, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs, src/AzuraCast.NET/AzuraCastInstanceRegistry.cs, samples/*/*.csproj, scripts/PackageSuppression.psm1]
last_reviewed: 2026-12-25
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

Every pack compares the public API with the last release ([the API baseline](../200-development/025-build-and-test.md#the-api-baseline)).
It does not see a changed default value, a changed nullability or a property that becomes `required`, so the review looks for those and for the rest of [what breaks a caller](130-csharp-libraries.md#compatibility).

1. **Within one AzuraCast version nothing breaks.**
   In the releases `<x.y.z>`, `<x.y.z>.1` and so on no public type or member is removed.
   No signature, parameter name, nullability, default value or target framework changes in a way that breaks a caller, because the fourth number promises a fix of the wrapper only ([the version scheme](../500-operations/025-releases.md#the-version-scheme)).
2. **A new member of a public interface is no breaking change, so a missing operation need not wait for the next AzuraCast version.**
   Only a class that implements the interface itself, such as a fake in a test, has to add the member, so the changelog lists it under `### Added` with the name of the interface.
   The pack reports it as `CP0006`, and the pull request records it in `CompatibilitySuppressions.xml`.
3. **[IAzuraCastConnectionResolver](../../src/AzuraCast.NET/IAzuraCastConnectionResolver.cs) is the one interface that an application implements in production.**
   A new member without a default implementation is a breaking change there, although the pack reports the same `CP0006`.
4. **The version that [may carry a breaking change](130-csharp-libraries.md#compatibility) is the next AzuraCast version,** and the change is listed under `### Breaking` in the section of that version in [CHANGELOG.md](../../CHANGELOG.md).
5. **`CompatibilitySuppressions.xml` holds only a break that these rules allow,** because the pack no longer reports what an entry names.
   Until the next AzuraCast version that is the `CP0006` of a new interface member alone, except on the connection resolver, and [PackageSuppression.psm1](../../scripts/PackageSuppression.psm1) makes the local check refuse anything else.
   For a new AzuraCast version it is every break since the last release, and the review compares the entries with `### Breaking`.
6. **The 18 public methods that send a file take the `IProgress<long>` before the `CancellationToken`** until the next AzuraCast version, because moving a parameter breaks callers.
   This departs from the rule for [signatures](250-csharp-async.md#signatures) (RUL0011), which puts the token in front of the progress.
7. **Version 0.24.3.2 carries one break, the rename of the area `Public` to `PublicApi`,** which the owner allowed on 2026-12-28, so that callers get the name before the next AzuraCast version.
   `Public` is a reserved word in Visual Basic, and no release has both names, because a type cannot be in two namespaces.
   [PackageSuppression.psm1](../../scripts/PackageSuppression.psm1) allows the breaks of this rename in exactly that version, and refuses every other break within 0.24.3.
   The exception is deleted when 0.24.3.2 becomes the [API baseline](../500-operations/025-releases.md#the-api-baseline).

## Registration

**A second registration of one name fails with `InvalidOperationException` instead of doing nothing,** because a name has one configuration.
A second call would add its options on top of the first one and give the same named HTTP clients their handlers again, and nothing would report that.
The options and the HTTP configuration of the shared clients of the factory take one registration too.
This departs from the rule for a [public API](130-csharp-libraries.md#public-api) that a registration method can be called twice, and [the registrations](../100-architecture/015-clients.md#how-they-work-together) say which calls fail.
