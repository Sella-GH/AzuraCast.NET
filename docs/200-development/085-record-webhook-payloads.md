---
title: Capture the webhook payloads from a local AzuraCast
type: guide
summary: Cause every trigger of a generic webhook on a quiet local AzuraCast, save the raw bodies that it posts and let the recorder anonymise them into the fixtures of the payload tests.
audience: [agent, human]
covers: [scripts/Save-AzuraCastWebhookPayloads.ps1, scripts/AzuraCastWebhooks.psm1, scripts/AzuraCastStation.psm1, tests/AzuraCast.NET.Recorder/PayloadAnonymiser.cs, tests/AzuraCast.NET.Tests/Stations/Webhooks/WebhookPayloadTests.cs, tests/AzuraCast.NET.Tests/Fixtures/Webhooks/**]
last_reviewed: 2026-12-25
status: current
---

# Capture the webhook payloads from a local AzuraCast

This guide captures the bodies of the webhooks that a local AzuraCast posts into the fixtures of the payload tests.
It belongs to [Record test fixtures from a local AzuraCast](055-record-fixtures.md).

AzuraCast posts webhook bodies ([Receive AzuraCast webhooks](../300-guides/receive-webhooks.md)) to a receiver, so no API call returns them and the recorder cannot request them.
The script [Save-AzuraCastWebhookPayloads.ps1](../../scripts/Save-AzuraCastWebhookPayloads.ps1) starts a receiver of its own, causes each trigger, presses the test button and saves what arrives, and the recorder anonymises the files into [tests/AzuraCast.NET.Tests/Fixtures/Webhooks/](../../tests/AzuraCast.NET.Tests/Fixtures/Webhooks/).

## Before you start

- Seed the server and run the history script, as [Seed a local AzuraCast for the recording](095-seed-the-server.md) describes, and record the other fixtures first, because they need the listeners of the history.
- Wait until the listeners of the history have left, or stop them with the commands below, and wait a minute until the server counts none.
  The bodies show the number of listeners, and the script refuses a station that has any.
- Set the environment variables `AzuraCast__BaseUrl` and `AzuraCast__ApiKey`, because the script reads no user secrets ([Store the base URL and the key](055-record-fixtures.md#store-the-base-url-and-the-key)).

These commands stop the listeners, and the first one ends the loop of the HLS listener:

```bash
docker exec azuracast pkill -f hls.m3u8
docker exec azuracast pkill curl
```

## Steps

### Run the script

Send [livefeed-prepare.json](../../tests/AzuraCast.NET.Recorder/livefeed-prepare.json) first, because the station counts the listener of the script only during a [longer track](065-fixture-runs.md#record-the-listener-numbers), and the script right after it, so that the song change comes before the track:

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release -- --list livefeed-prepare.json
```

Run the script with a folder outside the repository, because the raw bodies hold the real host:

```bash
pwsh scripts/Save-AzuraCastWebhookPayloads.ps1 -OutputDirectory ../webhook-payloads
```

With `-WhatIf` it names the container and changes nothing.
Send `livefeed-restore.json` in the same way when it has ended.

It takes about five minutes (2026-12-18) and does the following, one trigger at a time, because no header and no field of a body names its trigger:

- It turns the administrator setting `filter_local_user_urls` off, because AzuraCast refuses a webhook URL on the loopback address while it is on, and gives it its earlier value back at the end.
- It starts a PHP receiver inside the container (`php -S 127.0.0.1:9000`) that appends every call to a log, and adds a generic webhook to station 1 that points at it.
- It waits for a song change, lets a listener connect and leave, stops and starts the backend of the station for the offline and online events.
- It streams a DJ session of `probe_dj`, to which it gave a new random password at its start, for the live connect and disconnect, and sends a title to the harbor of the DJ port (`/admin/metadata?mount=/&mode=updinfo`) for the song change of the DJ.
- It presses the test button.
- It deletes the webhook, restores the setting, stops the receiver and starts a backend that it stopped, also when a payload does not arrive.

### Anonymise the raw bodies

Anonymise the raw bodies into the fixtures:

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release -- --payloads ../webhook-payloads
```

The recorder collects the names of the server like for a recording, applies the [rules](055-record-fixtures.md#what-the-recorder-replaces), refuses a body that still holds the key or the host, and writes one file per payload into the Webhooks folder of the fixtures, or into the folder that you give as an argument.

## Check the result

```bash
dotnet test --solution AzuraCast.NET.slnx -c Release
```

[`WebhookPayloadTests`](../../tests/AzuraCast.NET.Tests/Stations/Webhooks/WebhookPayloadTests.cs) lists every file and checks the station state that its name promises.

The IDs and times in a payload are the live state of the call, like those of now playing, so a second capture changes them.

## Background

### Let the seed webhook send

AzuraCast stores `last_message_sent` in the `metadata` of a webhook only after a real message was sent without a connection error, whatever status the receiver answered, and the test button does not store it, so the seed webhook shows `metadata` as `null` until a real message reaches a receiver.
The first step of the [history script](095-seed-the-server.md#run-the-history-script) does this, and the anonymiser needs no rule for it, because the URL of the seed webhook is already the placeholder host.
It changes nothing and stops when now playing of the station answers 404, because only the now-playing process sends the message:

1. It adds the line `127.0.0.1 azuracast.example` to `/etc/hosts` inside the container and turns the administrator setting `filter_local_user_urls` off, because AzuraCast refuses a loopback address while it is on.
2. It starts the PHP receiver of [Run the script](#run-the-script) on port 9000 and stops the backend of station 1, which sends `station_offline` to the webhook.
3. It starts the backend again, waits until `GET /api/station/1/webhook/1` shows `metadata.last_message_sent`, and removes the host entry, the receiver and the setting change, also when no message arrives.

`last_message_sent` is the time of the message, so it changes with every run of the history script.
The backend that the recorder stops later sends to a name that no longer resolves, which fails and leaves the stored time as it is.
