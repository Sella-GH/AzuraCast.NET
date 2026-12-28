---
title: Recorded error and success answers
type: reference
summary: The kinds of error answers that the fixtures take from the server, the writes whose success answers the recorder keeps, and the success answers that it cannot cause.
audience: [agent, human]
covers: [tests/AzuraCast.NET.Recorder/operations.json, tests/AzuraCast.NET.Tests/RecordedAzuraCastClient.cs, tests/AzuraCast.NET.TestSupport/ResponseAnonymiser.cs]
last_reviewed: 2026-12-24
status: current
---

# Recorded error and success answers

This page lists the error and success answers in the fixtures of [Record test fixtures from a local AzuraCast](../200-development/055-record-fixtures.md), and the success answers that the recorder cannot cause.

## Error answers

The tests of an error replay an answer that the server gave, not one that a test writes by hand.
A test loads the fixture of its own call with [`RecordedAzuraCastClient.FromFixtures`](../../tests/AzuraCast.NET.Tests/RecordedAzuraCastClient.cs), which matches the method and the path with its query exactly, so each operation that a test shows to fail has its own recording.
An error fixture is named after the call, for example `station-1-playlist-99999-put-not-found`.
The recording takes these kinds from the server:

- A missing record: the call with an ID that does not exist, such as `/api/station/1/playlist/99999` for every method that names a playlist.
  Such a call changes nothing.
  AzuraCast answers 404 with the type `Error` to the plain get, change and delete of a record by its ID, and with the type `NotFoundException` to most other routes of a record (clone, toggle, order, intro, art and the like) and to a station, a podcast or a file by its unique ID.
  The broadcast list and the broadcast download of a streamer answer `Error` too.
  A clone of an unknown webhook answers 404 as `text/html` without a body.
  An upload to an unknown mount intro or streamer art answers 404 only to a multipart request, so its operation has an `uploadFile`.
  The art of a file has a route for POST and DELETE only for an ID without a hyphen, so such a call names an ID without one.
- A call without a key or with an unknown one: the operation sets `noKey` or `wrongKey`.
  The answer is 403 with the type `NotLoggedInException`.
- A key without the permission: a role without any permission, a user with that role, and the API key of that user, which AzuraCast creates only in a web session of that user.
  The `setup` operations of the [list](../../tests/AzuraCast.NET.Recorder/operations.json) create all three, the key with [`loginFile`](../200-development/055-record-fixtures.md#add-the-operation-to-the-list) and the capture `limitedKey`, and the operations that need the key set `limitedKey`.
  Answers are 403 with the type `PermissionDeniedException`; a denied write changes nothing, so it is recorded with the limited key, never with the administrator key.
- A station without the feature: the station `rw88_doomed` (fixed ID 9) of the administration calls, which AzuraCast creates with streamers, on-demand media and requests switched off, between its create and its delete.
  AzuraCast answers 500, not 404, with the type `StationUnsupportedException`.
  The answer is recorded from that station, never from station 1, whose features the other fixtures use, and the test calls station 9.
- A rejected body: a body that the server refuses before it saves anything, such as an empty object or an invalid enum value.
  The body is chosen so that it cannot change the server when it is valid.

Some calls answer differently from what their name suggests: an invalid log key answers 500 with the type `Exception`, an unknown queue answers 500 with the type `ValueError`, and a quota of an unknown type answers 200.
The tests assert what the server answers.

## Success answers

The tests of a write replay the answer that the server gave to it, not a status body that a test writes by hand.
The writes run against station 1, a user `rw88-limited@example.com` with the role `rw88-no-permissions`, and the resources that the list creates with the prefix `rw88` on station 1 and deletes again.
The list creates the role, the user and the key of that user (in a web session, see `loginFile`) with `setup` operations before the first operation that needs them, and deletes them at its end.
The calls of the administration on a station create, update, clone and delete a station of their own, `rw88_doomed` with the fixed ID 9, which also answers the calls of a station without a feature and the next song of a station without media.
The list orders its calls so that a write does not change an answer that a later read of the same run records, and it deletes again what it creates when a second run on the same server would otherwise find it, so the list can run twice on one server.
Everything else that a run changes, a [reset](../200-development/095-seed-the-server.md#reset-the-server) restores.
A capture from a list of station 1 picks the `rw88` resource by its name, such as `[path=rw88-a.mp3].id`, never by its position, because station 1 also holds the seed, and a delete of the wrong row removes a file or a playlist that the fixtures show.
What the list switches on station 1 for a call, such as the recording of broadcasts, it switches back afterwards, and what it overwrites, such as the name of the station and its custom Liquidsoap sections, it writes back with the values of the seed.
The recorder sends the writes of the account that succeed with the key of the rw88 user, whose password is new for every run, as [passwords of the run](../200-development/055-record-fixtures.md#passwords-of-the-run) describes, and the list deletes the user at its end.

What the server answers that a test would not guess:

- An upload answers with a status body, not with the new record, so a call reads the record from the list.
- The list of requestable songs is cached for a minute, so the list clears the cache before it reads it.
- A queue entry exists only after the backend of the station has run, so the list restarts the backend and stops it after a pause.
- The queue of station 1 changes by itself, so the list stops the backend at its end, clears the queue, asks the server for four songs, lets the backend run until it has sent the first entry to the AutoDJ (`waitFor`) and stops it again.
  The backend sends two entries at once and the queue builder adds a fifth, so the list deletes the fifth and reads the queue, which then holds four entries with the first two sent.
- The request report lists only the requests that the AutoDJ has not played yet, and it plays the two of the seed within minutes, so the list requests a song with the key, reads the report and clears the pending requests later.
  The server refuses a song for about ten minutes after a request that the AutoDJ has queued, so a [second recording](../200-development/065-fixture-runs.md#which-runs-a-situation-needs) waits that long.
- A request without a key waits for the `request_delay` of its station, but at least 15 seconds, after any request from the same address, on any station and with or without a key, so the request without a key waits 15 seconds (`delaySeconds`) and asks for another song than the request of the report.
- A relay lives 90 seconds, and only the undocumented `POST /api/internal/relays` creates one, with a remote relay on every mount of every station, so the list calls it last, before `admin-relays` and `station-1-relays`.
  Since 0.24.2 the relay list sends no `id`, although the document lists one, so a [patch](../200-development/135-model-generator.md#fix-a-document-defect-with-a-patch) removes it from the model.
- The answer to the registration of a two-factor secret holds a secret, which the recorder replaces by `<secret>`.
- The options of a passkey registration come with the cookie `app_session`, whose session holds their challenge.
  The recorder keeps no `Set-Cookie` header, so the test adds one to the fixture `account-webauthn-register`.

The recorder cannot cause some success answers:

- The `200` answers with `success` set to `false` of a batch of playlist members, podcast episodes or streamer broadcasts: the library turns them into an exception, and the server answers `success` set to `true` for the same calls, which the recorder checks with `station-1-playlist-members`, `station-1-podcast-batch` and `station-1-streamer-broadcasts-batch`.
- The download of a broadcast, because it is audio and a fixture holds text.
  The delete is recorded: the `source` operation streams a DJ session into station 1 while the list lets it record broadcasts.
- The live feed of now playing (`public-nowplaying-live-station-1`), an endless stream of events that the recorder cannot read to its end, which [its own page](../200-development/125-capture-the-live-feed.md) captures.
- Binary downloads of media (`/file/{id}/play`, `/files/download`), because a fixture holds text.
- The confirmation of a two-factor secret and the registration of a passkey, which need a one-time code or an authenticator, and the calls of one passkey, which need a registered one.
- The global uploads and installs (`/admin/shoutcast`, `/admin/rsas`, `/admin/rsas/license`, `/admin/stereo_tool`, `/admin/custom_assets/{type}`, `PUT /admin/updates`) and `POST /admin/send-test-message` with a configured mail, which would change the installation.
- The request path with an escaped slash, which no song can have.
