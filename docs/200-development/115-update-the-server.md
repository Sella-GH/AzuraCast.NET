---
title: Update the local AzuraCast to a new version
type: guide
summary: Move the local AzuraCast of the recording to the AzuraCast version of a new OpenAPI snapshot without losing its seed and history, and check the version it runs.
audience: [agent, human]
last_reviewed: 2026-12-24
status: current
---

# Update the local AzuraCast to a new version

Use this guide when the [snapshot](../500-operations/095-update-the-openapi-snapshot.md) moves to a new AzuraCast version, because every fixture then comes from a server of that version.
It belongs to [Record test fixtures from a local AzuraCast](055-record-fixtures.md).
An update keeps the seed and the history of the server, so it replaces a new install.

## Before you start

- A server that was installed on the stable release channel, as [Install AzuraCast with Docker](055-record-fixtures.md#install-azuracast-with-docker) describes, so `.env` holds `AZURACAST_VERSION=stable`.
- The API key of the server, as [Store the base URL and the key](055-record-fixtures.md#store-the-base-url-and-the-key) keeps it.

## Steps

### Update the script and AzuraCast

In the folder of the installation (in the WSL distribution on Windows), update the script first and then AzuraCast, as the [update guide](https://www.azuracast.com/docs/getting-started/updates/) of AzuraCast says:

```bash
./docker.sh update-self
./docker.sh update
```

The update pulls the image of the channel in `.env` and starts the containers again, which stops the stations and ends the connected listeners.

## Check the result

```bash
curl -A AzuraCast.NET -H "X-API-Key: <api key>" http://127.0.0.1/api/admin/updates
```

`current_release` is the `info.version` of the snapshot.
An older `current_release` means that the image of the new version is not published on the stable channel yet.

## Related

- [Which run a fixture needs](065-fixture-runs.md#which-runs-a-situation-needs) says which runs come after the update.
- [Update the OpenAPI snapshot](../500-operations/095-update-the-openapi-snapshot.md) is the runbook that calls this page.
