---
title: Record test fixtures from a local AzuraCast
type: guide
summary: Run AzuraCast in Docker, give the recorder a key of that server, record anonymised responses into the test fixtures and review them before a commit.
audience: [agent, human]
covers: [tests/AzuraCast.NET.Recorder/**, tests/AzuraCast.NET.Recorder.Tests/**, tests/AzuraCast.NET.TestSupport/**, tests/AzuraCast.NET.Tests/FixtureLeakTests.cs, tests/AzuraCast.NET.Tests/FixtureLeakScanner.cs, scripts/Add-AzuraCastHistory.ps1, scripts/Save-AzuraCastWebhookPayloads.ps1]
last_reviewed: 2026-12-24
status: current
---

# Record test fixtures from a local AzuraCast

The library tests replay responses that [tests/AzuraCast.NET.Recorder/](../../tests/AzuraCast.NET.Recorder/) recorded from a local AzuraCast, so they need no server and no secret.
The OpenAPI document is wrong in places (untyped answers, undocumented request bodies, PHP's `[]` for an empty object), so only a recorded answer shows what a real server sends.
Record again when a test needs an operation that has no fixture yet, or when the AzuraCast version of the [OpenAPI snapshot](../500-operations/105-openapi-snapshot.md) changes.
[Which run a fixture needs](065-fixture-runs.md) says which of the runs below a situation needs.

## Before you start

- Finish the [setup](005-setup.md) and install Docker; on Windows, Docker Desktop with WSL 2 and its WSL integration switched on for the distribution of the installation, because in a distribution without a `docker` command `docker.sh` offers to install a Docker Engine of its own, with Yes as the default.
  On Windows, a [contributor box](105-contributor-box.md) brings the setup, Docker, the [install](#install-azuracast-with-docker), the [test data](#load-the-test-data) and the [user secrets](#store-the-base-url-and-the-key) in a WSL distribution of its own.
- Record only from a server that you run yourself for this purpose, never from a production server: the recorder reads its user list and settings and changes them, as the warning of [Run the recorder](#run-the-recorder) says.
  The server is a throwaway: it has no productive use, a run may change it anywhere, and a [reset](095-seed-the-server.md#reset-the-server) restores it.
- Read the [security rules](../000-handbook/080-security.md#secrets-and-identifiers): the key and the host stay outside the repository.

## Steps

### Install AzuraCast with Docker

Install AzuraCast with Docker as its [documentation](https://www.azuracast.com/docs/getting-started/installation/docker/) describes, on the stable release channel, which is the version of the [snapshot](../500-operations/105-openapi-snapshot.md) (0.24.5 on 2026-12-31).
The rolling release channel (`AZURACAST_VERSION=latest`, the default of `docker.sh install --defaults`) holds fields that no stable server sends, so a fixture from it is wrong.
On Windows, run these commands inside a WSL distribution.
Fetch `docker.sh` from the `stable` branch of AzuraCast and switch the channel before the install:

```bash
sudo mkdir -p /var/azuracast
sudo chown "$USER": /var/azuracast
cd /var/azuracast
curl -fsSL https://raw.githubusercontent.com/AzuraCast/AzuraCast/stable/docker.sh -o docker.sh
chmod a+x docker.sh
./docker.sh setup-release stable
./docker.sh install --defaults
```

Answer the question about updating the script as you like.
The install asks again whether to switch from the stable channel to the rolling release: answer No, the default.
It ends with the error `The "--defaults" option does not exist` and starts the containers anyway: `docker.sh` passes the option to the installer and to the setup of AzuraCast, and the setup of 0.24.5 has no such option, so [Load the test data](#load-the-test-data) runs the setup instead.
Alternatively write `AZURACAST_VERSION=stable` into the `.env` of the installation before the first start.
When the snapshot moves to a new version, [update the server](115-update-the-server.md) instead of installing it again.

### Load the test data

Load the test data of AzuraCast instead of the setup in the web interface.
It creates an administrator, the station 1 with two mounts and the role Demo Account, and it sets the API key that the recorder needs, because the recorder reads the user list and the settings to learn which names to replace.
Wait until `curl -A AzuraCast.NET http://127.0.0.1/api/status` shows `"online":true`, about half a minute after the install.
Choose the e-mail address, the password and a key of the shape of 16 hexadecimal characters, a colon and 32 hexadecimal characters (`echo "$(openssl rand -hex 8):$(openssl rand -hex 16)"` makes one), and keep them outside the repository:

```bash
docker exec --env INIT_ADMIN_EMAIL=<e-mail address> --env INIT_ADMIN_PASSWORD=<password> --env INIT_ADMIN_API_KEY=<api key> azuracast azuracast_cli azuracast:setup --load-fixtures
```

### Store the base URL and the key

Store the base URL and the key in the user secrets of the recorder, outside the repository:

```bash
dotnet user-secrets set "AzuraCast:BaseUrl" "http://127.0.0.1/" --project tests/AzuraCast.NET.Recorder
dotnet user-secrets set "AzuraCast:ApiKey" "<api key>" --project tests/AzuraCast.NET.Recorder
```

Use the address `127.0.0.1`: `localhost` can resolve to `::1` first, where the container may not answer.
The environment variables `AzuraCast__BaseUrl` and `AzuraCast__ApiKey` work as well, and the scripts of the [seed](095-seed-the-server.md) and of the [webhook payloads](085-record-webhook-payloads.md) read only these, so set them too.
The list itself creates the user without the permission and its key for the operations with `limitedKey`, as [error answers](../400-reference/135-recorded-answers.md#error-answers) describes.

### Seed the server

[Seed the server](095-seed-the-server.md) once, so that no answer is empty but [a few](095-seed-the-server.md#the-answers-that-stay-empty).

### Add the operation to the list

Add the operation to [operations.json](../../tests/AzuraCast.NET.Recorder/operations.json): a `name` that becomes the file name (letters, digits, `-` and `_`), the `method`, the `path` with its query, and optionally these:

- `bodyFile`, the JSON request body, as a path relative to the list; the bodies are in [bodies/](../../tests/AzuraCast.NET.Recorder/bodies/).
  A name in braces in the body, such as `{role}`, stands for a captured value like in a path.
- `noKey` to send no key.
- `wrongKey` to send a made-up key of the right shape, which the server does not know.
- `limitedKey` to send the limited key instead of the administrator key, to record the answer to a key that lacks the permission.
  The key is the value that an earlier operation captured under the name `limitedKey`, or else `AzuraCast:LimitedApiKey` (environment variable `AzuraCast__LimitedApiKey`) when the setting exists.
- `loginFile`, a JSON file with `username` and `password`, to send the call with a web session of that user instead of an API key, because AzuraCast creates the first API key of a user only in a web session.
- `uploadFile` and `uploadField` to send a file from [bodies/uploads/](../../tests/AzuraCast.NET.Recorder/bodies/uploads/) as a multipart form, in the part `uploadField` (default `file`), instead of a JSON body.
- `capture`, a map of names to places in the answer, such as `{ "playlist": "id" }` or `{ "queue": "0.links.self#last" }`: properties and array indices separated by dots.
  A negative index counts from the end (`-1` is the last element), and `[name=value]` selects the element of an array whose property `name` has that value (`[name=Morning show].id`), and `#last` takes the part of a link after its last slash.
  A later `path` names a captured value in braces, such as `/api/station/{station}/playlist/{playlist}`, and the fixture keeps the path with the value, which the rules of [What the recorder replaces](#what-the-recorder-replaces) anonymise like the body (a UUID in a path is replaced).
  A suffix `~` and a regular expression takes the first group of the expression from the text of the value, such as `logs.0.context.annotation~sq_id="(\d+)"`.
- `canonical` to give a captured name the fixed value that the fixtures show, see [Fixed IDs](075-fixture-fixed-ids.md).
- `rewrite` to replace real IDs in the answer by their fixed values, see [Fixed IDs](075-fixture-fixed-ids.md).
- `source` to stream an audio file to the DJ port of a station instead of calling the API, as a DJ program does: `{"port": "{djPort}", "username": "rw88_dj", "password": "{streamerPassword}", "file": "bodies/uploads/rw88-a.mp3"}`.
  The session ends after `seconds` (5 by default), which gives the server a broadcast of the streamer.
- `setup` to send the call and capture its values but write no fixture, for what only prepares or cleans up the server.
- `delaySeconds` to wait before the call, for what the server finishes in the background.
- `waitFor`, a place and a value such as `0.sent_to_autodj=true`, to send the call again every half second (for up to 30 seconds) until the answer shows the value, for what the server does at a time that it does not give.

A name in braces that no operation captured can also be a [password of the run](#passwords-of-the-run) or a [date of the run](075-fixture-fixed-ids.md#dates-of-the-run).

An error fixture sends a request that the server rejects, such as a body that fails validation; use a call that changes nothing on the server.
The list keeps calls that can run again on a new server: reads, calls that change nothing, and the writes of the [success answers](../400-reference/135-recorded-answers.md#success-answers), which create what they need with a `setup` operation, capture its ID and delete it again.
Put the create before the writes that name the ID, and the delete after them.
Never write a fixed ID into a path: a call on a resource that a run does not create again writes a 404 over its fixture on the next run.

### Run the recorder

> [!WARNING]
> The recorder deletes global resources of the server and writes its system settings.
> Run it only on a server that you installed for this purpose and can [reset](095-seed-the-server.md#reset-the-server).

Run the recorder from the repository root, while the listeners of the seed are still connected.
It runs every entry of the list on the server, and some entries delete global resources, such as the custom background and the installed Shoutcast, Stereo Tool and RSAS, and write the system settings `instance_name` and `history_keep_days`.

```bash
dotnet run --project tests/AzuraCast.NET.Recorder -c Release
```

It writes one file for each entry of the list without `setup` into [tests/AzuraCast.NET.Tests/Fixtures/](../../tests/AzuraCast.NET.Tests/Fixtures/), or into the folder given as the first argument, and overwrites a file of the same name.

### Review the changed fixtures

Review every changed fixture with `git diff` before you commit it, and commit only the fixtures that a test needs and that changed in a way that matters.
A fixture that is thinner than the committed one (fewer rows, fewer properties, an empty answer where the committed one has data) means that the seed did not reach the server, so [seed](095-seed-the-server.md) again instead of committing it.
Do not commit what [a second run](#check-the-result) changes anyway.
The default history (`station-1-reports-history-default`) grows with every hour that station 1 plays, and the audit log (`admin-auditlog`) with every recording, to several megabytes on a server that has run for a day, so keep their committed fixtures unless a test needs the new rows.
A test server that has played for two weeks holds more history than one recording takes (about 230,000 rows on 2026-12-31), so record this fixture again only on a [reset](095-seed-the-server.md#reset-the-server) server.

## Passwords of the run

The accounts that the list creates need passwords, and no password is written into the repository.
The recorder makes two of 32 letters and digits with `RandomNumberGenerator` at the start of every run and offers them as names in braces, like a captured value: `{userPassword}` for the rw88 user, its web login (also in the file of `loginFile`) and its change of password, and `{streamerPassword}` for the streamers.
Both are secrets.
`IsUnsafe` refuses a fixture whose path, body or headers hold one, and no log message carries one, so a server that echoes a password makes the operation fail instead of writing it.
The seed list uses the same names, so its accounts have passwords that nobody knows, which no test needs.

## What the recorder replaces

Before it writes a file, the recorder replaces in the path, the body and the kept headers (`Retry-After`, `Location`, `Allow`, `WWW-Authenticate`):

| What | Replaced by |
|---|---|
| The base URL and every other origin the server reports for itself, plain and JSON-escaped | `https://azuracast.example` |
| The key, and anything of the shape of a key | `<api key>` |
| The ID of the key | `<api key id>` |
| The token of a log-in link (`login-as/<user>/<token>`) | `<token>` |
| Passwords and other credentials: the value of every property with a name such as `source_pw`, `mail_smtp_password` or `apikey`, also inside the changes that the audit log holds as text, every password hash, and the key and the passwords in a Liquidsoap configuration | `<password>` |
| The secret of a two-factor registration (`"secret"` and `secret=` in its URI) | `<secret>` |
| Station names and short names, user names and the instance name, as the lists of the server give them, in each spelling with escapes, and only when at least three characters long | `Station 1`, `station_1`, `User 1`, `Instance name` |
| The avatar service of an account (`https://seccdn.libravatar.org/avatar/<hash>?...`, with or without `seccdn.`) | `https://avatar.example/avatar/00000000000000000000000000000000?size=N`, because the hash names the e-mail address, and `https://avatar.example` for the address without a hash |
| E-mail addresses outside `example.com`, `example.org` and `example.net` | `user1@example.com`, `user2@example.com`, ... |
| IPv4 and IPv6 addresses outside the documentation ranges, except `0.0.0.0` and `::` | `192.0.2.1`, `2001:db8::1`, ... |
| UUIDs | `00000000-0000-4000-8000-000000000001`, ... |
| The upload time in the file name of an uploaded asset, such as `/static/uploads/album_art.<time>.png`, `/art-<time>.jpg` of a streamer, a podcast or an episode and `/art/<unique ID>-<time>.jpg` and `/waveform/<unique ID>-<time>.json` of a file, also with the escaped slashes of a webhook payload | `1797523855` as the time, because the time of the upload differs on every server |

A file that still holds the key or the host after the replacement is not written, and the recorder reports the operation as failed.

## Check the result

```bash
dotnet test --solution AzuraCast.NET.slnx -c Release
```

The tests pass, including [`FixtureLeakTests`](../../tests/AzuraCast.NET.Tests/FixtureLeakTests.cs).
That test fails when a committed fixture holds a key, a UUID that the recorder did not number, the token of a log-in link, a password or a password hash, an address outside the documentation ranges, an e-mail domain other than the example domains or a URL host that is neither a placeholder nor one of the public hosts that the test allows.
A placeholder is `azuracast.example`, a host under `.example`, or `example.com`, `example.org`, `example.net` and the hosts under them.
A second recording on the same server changes some of the fixtures.
These are the answers that hold the time of the call (`status`, `time`, the `exported_at` of an export, a log line) or the live state of the server (now playing, the queue and its numbers, the history, the listener and report numbers, the used storage, the random challenge of a passkey and the name of a test log of the certificate).
The [fixed IDs](075-fixture-fixed-ids.md) hide the IDs of everything that a run creates.
Only the live state differs in more than the time:

- The songs of now playing, the history and the queue with their `sh_id`, song IDs and art hashes.
- The numbers of the audit log and of the debug logs.
- The file that a shuffled playlist queues first.
- The random delimiters (`str_xxxxx`) that AzuraCast writes into the Liquidsoap configuration.
- The listener numbers of the reports ([why](065-fixture-runs.md#the-order-of-a-second-recording)).
- The order of rows that the server does not sort: the keys of `admin-api-keys` and `account-api-keys`, which the tests find by comment, the listeners, and the songs that tie in a report.

The tests assert none of these values, only the shape of these answers and the values that the [fixed IDs](075-fixture-fixed-ids.md) or the seed make stable, so a second recording needs no test edit.

## Check an answer by hand

AzuraCast answers an error as a line of text with the type `text/html` to a `curl` user agent, but as JSON to the library and the recorder.
Set another user agent for a manual check, for example `curl -A AzuraCast.NET`.

## Related

- [Build, pack and test](025-build-and-test.md) runs the tests that read the fixtures.
- [`RecordedResponseHandler`](../../tests/AzuraCast.NET.TestSupport/RecordedResponseHandler.cs) in [tests/AzuraCast.NET.TestSupport/](../../tests/AzuraCast.NET.TestSupport/) serves a fixture by method and path; two fixtures of the same method and path, such as `admin-settings` and `admin-settings-without-key`, cannot share one handler, so a test picks its fixtures by name.
