---
title: Breaking changes
type: reference
summary: The table of every breaking change of the library by version, with who is affected and how it shows, and the list of the versions with a page of their own.
audience: [human]
covers: [CHANGELOG.md]
last_reviewed: 2026-12-30
status: current
---

# Breaking changes

A new version of the library can ask you to change your code, and this page lists every such change since the first release.
Before you update, read each row whose version is newer than yours, up to the one that you update to.

| Version | Breaking change | Affects you when | How it shows |
|---|---|---|---|
| 0.24.4 | [A backup needs a storage location](0.24.4.md#a-backup-needs-a-storage-location) | You start a backup without `StorageLocation`, or set it from a `long?` | The build fails |
| 0.24.4 | [Three station permissions have a new number](0.24.4.md#three-station-permissions-have-a-new-number) | You store or send a permission as a number, or use an assembly that was built against an older version | **No error:** the number stands for another permission |
| 0.24.4 | [The token comes before the progress](0.24.4.md#the-token-comes-before-the-progress) | You pass the progress of an upload by position, or implement one of the interfaces | The build fails |
| 0.24.4 | [Each class logs under its own category](0.24.4.md#each-class-logs-under-its-own-category) | You compare a log category with `AzuraCast.Api` exactly | **No error:** the records no longer match |
| 0.24.4 | [The default limit of a webhook body is a property](0.24.4.md#the-default-limit-of-a-webhook-body-is-a-property) | You use `DefaultMaxBytes` as a constant, or assign `ParseAsync` to a delegate | The build fails |
| 0.24.3.2 | [The public area has a new name](0.24.3.2.md#the-public-area-has-a-new-name) | You use `client.Public` or its namespace | The build fails |

A change without an error needs a search in your code, because neither the build nor an exception points to it.

## The versions

A version that is not in this list has no breaking change:

- [Version 0.24.4](0.24.4.md): backups, station permissions, uploads, log categories and the limit of a webhook body
- [Version 0.24.3.2](0.24.3.2.md): the name of the public area

The first three numbers of a version are the AzuraCast version that it covers, so they say nothing about breaking changes ([the version scheme](https://github.com/Sella-GH/AzuraCast.NET/blob/main/docs/500-operations/025-releases.md#the-version-scheme)).

## Assemblies that were built against an older version

Build your application and every library of your own that uses AzuraCast.NET against the new version.
An assembly that was built against an older version looks for the old members, so it fails only at run time, for example with a `MissingMethodException`, where a build would have shown the error.

## Related

- [The changelog](https://github.com/Sella-GH/AzuraCast.NET/blob/main/CHANGELOG.md) lists everything that is new, changed or fixed in each version.
- [Troubleshoot the client](../../300-guides/troubleshoot-the-client.md)
