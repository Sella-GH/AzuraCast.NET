---
uid: apidoc
title: API Reference
type: reference
summary: The start page of the API reference of the DocFX site, a map of the entry points of the library with their guides, above the reference that DocFX generates for net11.0.
audience: [human]
covers: [docs/site/docfx.json, src/AzuraCast.NET/IAzuraCastClient.cs, src/AzuraCast.NET/IAzuraCastClientFactory.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/AzuraCastSharedClientOptions.cs, src/AzuraCast.NET/AzuraCastServiceCollectionExtensions.cs]
last_reviewed: 2026-12-24
status: current
---

# API Reference

This reference lists every public type of AzuraCast.NET, generated from its XML documentation comments.
It shows the net11.0 assembly; the net10.0 assembly has the same public API.
The table of contents lists every namespace; the groups below name the types to start from.

## The client

| Type | What it is |
|---|---|
| [IAzuraCastClient](xref:AzuraCast.Api.IAzuraCastClient) | The root of the API, which gives the four areas below. |
| [IAzuraCastPublicApi](xref:AzuraCast.Api.PublicApi.IAzuraCastPublicApi) | The public API, which needs no key. |
| [IAzuraCastAccountApi](xref:AzuraCast.Api.Account.IAzuraCastAccountApi) | The account of the user that the key belongs to, with its API keys. |
| [IAzuraCastAdminApi](xref:AzuraCast.Api.Admin.IAzuraCastAdminApi) | The administration of the installation. |
| [IAzuraCastStation](xref:AzuraCast.Api.Stations.IAzuraCastStation) | The API of one station. |

Guides: [Call the API](../../300-guides/call-the-api.md), [Transfer media files](../../300-guides/transfer-media-files.md) and [Create and store an API key](../../300-guides/create-and-store-an-api-key.md).

## Registration and options

| Type | What it is |
|---|---|
| [AzuraCastServiceCollectionExtensions](xref:AzuraCast.Api.AzuraCastServiceCollectionExtensions) | The `AddAzuraCast` methods that register the factory and the instances by name. |
| [AzuraCastClientOptions](xref:AzuraCast.Api.AzuraCastClientOptions) | The address, the key, the timeouts, the upload chunk size and the switches of one instance. |
| [AzuraCastSharedClientOptions](xref:AzuraCast.Api.AzuraCastSharedClientOptions) | The body and transfer timeouts, the upload chunk size and the switch for sensitive data of the clients of connections and resolvers. |

Guides: [Connect to an AzuraCast installation](../../300-guides/connect-to-an-installation.md), [Log the calls](../../300-guides/log-the-calls.md) and [Trace and measure the calls](../../300-guides/trace-and-measure-the-calls.md).

## Connections

| Type | What it is |
|---|---|
| [IAzuraCastClientFactory](xref:AzuraCast.Api.IAzuraCastClientFactory) | Makes a client for a connection, a resolver or an instance by name. |
| [AzuraCastConnection](xref:AzuraCast.Api.AzuraCastConnection) | The address and the key of one installation. |
| [IAzuraCastConnectionResolver](xref:AzuraCast.Api.IAzuraCastConnectionResolver) | Supplies the connection of each call. |
| [AzuraCastCallContext](xref:AzuraCast.Api.AzuraCastCallContext) | What a call is about, as the resolver receives it. |
| [AzuraCastClient](xref:AzuraCast.Api.AzuraCastClient) | Makes clients without a service collection. |

Guide: [Connect to an AzuraCast installation](../../300-guides/connect-to-an-installation.md).

## Errors

| Type | What it is |
|---|---|
| [AzuraCast.Api.Errors](xref:AzuraCast.Api.Errors) | The namespace of the exceptions, one for each kind of failure. |
| [AzuraCastException](xref:AzuraCast.Api.Errors.AzuraCastException) | The base of every exception for a failure of the server or the network. |

Guides: [Handle errors](../../300-guides/handle-errors.md) and [Troubleshoot the client](../../300-guides/troubleshoot-the-client.md).

## Live data

| Type | What it is |
|---|---|
| [AzuraCastNowPlayingWatchOptions](xref:AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlayingWatchOptions) | How the now-playing watch connects, waits and gives up. |
| [AzuraCastWebhookPayload](xref:AzuraCast.Api.Stations.Webhooks.AzuraCastWebhookPayload) | Reads the body of a webhook call. |

Guides: [Watch now playing](../../300-guides/watch-now-playing.md) and [Receive AzuraCast webhooks](../../300-guides/receive-webhooks.md).

## Station addresses

| Type | What it is |
|---|---|
| [AzuraCastStationUrls](xref:AzuraCast.Api.Stations.AzuraCastStationUrls) | Builds the public addresses of a station: its streams, their HLS playlists and the public player. |

Guide: [Call the API](../../300-guides/call-the-api.md).
