---
uid: apidoc
title: API Reference
type: reference
summary: The start page of the API reference of the DocFX site, a map of the types to start from and their guides.
audience: [human]
covers: [docs/site/docfx.json, src/AzuraCast.NET/IAzuraCastClient.cs, src/AzuraCast.NET/IAzuraCastClientFactory.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/AzuraCastSharedClientOptions.cs, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs]
last_reviewed: 2026-12-30
status: current
---

# API Reference

Every public type of the library, with the permission that each method needs.
Start with one of these types, or pick a namespace from the menu.

## The client

| Type | What it is |
|---|---|
| [IAzuraCastClient](xref:AzuraCast.Api.IAzuraCastClient) | The client, from which every call starts |
| [IAzuraCastPublicApi](xref:AzuraCast.Api.PublicApi.IAzuraCastPublicApi) | What everyone may see, without a key |
| [IAzuraCastStation](xref:AzuraCast.Api.Stations.IAzuraCastStation) | One station |
| [IAzuraCastAccountApi](xref:AzuraCast.Api.Account.IAzuraCastAccountApi) | The user of the API key |
| [IAzuraCastAdminApi](xref:AzuraCast.Api.Admin.IAzuraCastAdminApi) | The server |
| [AzuraCastStationUrls](xref:AzuraCast.Api.Stations.AzuraCastStationUrls) | The public addresses of a station |

Guides: [Call the API](../../300-guides/call-the-api.md), [Lists and filters](../../300-guides/lists-and-filters.md), [Media files](../../300-guides/transfer-media-files.md), [Station reports](../../300-guides/station-reports.md) and [Passkeys](../../300-guides/passkeys.md).

## Set up

| Type | What it is |
|---|---|
| [AzuraCastServiceCollectionExtensions](xref:AzuraCast.Api.AzuraCastServiceCollectionExtensions) | `AddAzuraCast` and `AddAzuraCastClientFactory` |
| [AzuraCastClientOptions](xref:AzuraCast.Api.AzuraCastClientOptions) | The options of a registered installation |
| [AzuraCastClient](xref:AzuraCast.Api.AzuraCastClient) | Makes a client without a host |

Guides: [Connect to AzuraCast](../../300-guides/connect-to-an-installation.md), [API keys](../../300-guides/create-and-store-an-api-key.md), [Logging](../../300-guides/log-the-calls.md), [Telemetry](../../300-guides/trace-and-measure-the-calls.md) and [Testing](../../300-guides/test-your-code.md).

## Connect at run time

| Type | What it is |
|---|---|
| [IAzuraCastClientFactory](xref:AzuraCast.Api.IAzuraCastClientFactory) | Makes a client by name, from a connection or from a resolver |
| [AzuraCastConnection](xref:AzuraCast.Api.AzuraCastConnection) | An address and a key |
| [IAzuraCastConnectionResolver](xref:AzuraCast.Api.IAzuraCastConnectionResolver) | Supplies the connection of each call |
| [AzuraCastCallContext](xref:AzuraCast.Api.AzuraCastCallContext) | What the resolver knows about a call |
| [AzuraCastSharedClientOptions](xref:AzuraCast.Api.AzuraCastSharedClientOptions) | The options of these clients |

Guide: [Connect at run time](../../300-guides/connect-at-run-time.md).

## Errors

| Type | What it is |
|---|---|
| [AzuraCastException](xref:AzuraCast.Api.Errors.AzuraCastException) | The base of every failed call |
| [AzuraCast.Api.Errors](xref:AzuraCast.Api.Errors) | The namespace with all exceptions |

Guides: [Errors](../../300-guides/handle-errors.md) and [Troubleshooting](../../300-guides/troubleshoot-the-client.md).

## Live data

| Type | What it is |
|---|---|
| [AzuraCastNowPlayingWatchOptions](xref:AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlayingWatchOptions) | The options of the live feed |
| [AzuraCastWebhookPayload](xref:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload) | Reads the body of a webhook |

Guides: [Now playing](../../300-guides/watch-now-playing.md) and [Webhooks](../../300-guides/receive-webhooks.md).
