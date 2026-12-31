---
name: upgrade-azuracast
description: Move this library to a new stable AzuraCast release - the snapshot, the changes outside the document, the server update, a new recording of every fixture, the fixes and the pull request. Use when AzuraCast publishes a new version, when the owner says AzuraCast was updated, or for a pull request of the branch openapi/update.
---

# Upgrade the covered AzuraCast version

Input: a new stable AzuraCast release, usually only its version number.
Output: one pull request on the branch `openapi/update` that covers the new version, with every fixture that the release reaches recorded from a server of that version, and a report of what the release changed for the library.

All paths are relative to the root of the repository.
The runbook [Update the OpenAPI snapshot](../../../docs/500-operations/095-update-the-openapi-snapshot.md) owns the steps, the commands and their checks.
This skill adds what the runbook leaves to judgement: how to find a change that the document hides, how to tell a real change of a fixture from noise, and which choices belong to the owner.
Read the runbook first, then the pages that it and this skill name, and follow the runbook from its first step.

## Before you start

- Read [AGENTS.md](../../../AGENTS.md), the runbook, [Record test fixtures](../../../docs/200-development/055-record-fixtures.md), [Which run a fixture needs](../../../docs/200-development/065-fixture-runs.md), [Seed the server](../../../docs/200-development/095-seed-the-server.md) and [Capture the webhook payloads](../../../docs/200-development/085-record-webhook-payloads.md).
- The local AzuraCast must be one that exists for the recording, never a production server, and its key goes to the recorder through the environment, never into a file of the repository or a log ([security](../../../docs/000-handbook/080-security.md)).
- The source is the newest stable release tag; AzuraCast `main` only when the owner asks for it.
- Run the long commands in the background: the snapshot script, the history script, the recording, the payload capture ([how long the runs take](../../../docs/200-development/065-fixture-runs.md#what-each-run-leaves)), the tests and the local check.
  Work on the documents and the release notes while they run.

## 1. Update the snapshot

Run the runbook steps 1 to 3.
Read the body of the dry run before the real run: every line of the `oasdiff` changelog must follow from the release notes.
The body lists only the fixtures of operations that changed in the document, so it is never the full list of fixtures to record.

## 2. Find what the release changed outside the document

The document describes what AzuraCast meant to send; the server sends what its PHP code writes.
Run the runbook steps 4 and 5, and read in this order:

1. The section of the release in [`CHANGELOG.md`](https://github.com/AzuraCast/AzuraCast/blob/stable/CHANGELOG.md) of AzuraCast at the new tag (`gh api "repos/AzuraCast/AzuraCast/contents/CHANGELOG.md?ref=<tag>" --jq .content` and decode it).
2. The changed files of `backend/src/` between the two tags, and the diff of each controller, entity, `Entity/Api/` class and route file that an operation of the library reaches.

Look hardest for changes that alter an answer without a change of the document:

| Sign in the diff | What it can do to the library |
|---|---|
| An entity that now implements `JsonSerializable` | The answer holds only the fields that `jsonSerialize` writes, in its formats, so a required property can vanish and a date can change its form |
| New serialisation groups or a new `getContext` of a controller | A field is left out for a key without a permission, or for everyone |
| A setter or getter that changes a value | A value arrives in another form |
| A new middleware or permission on a route | A call that worked answers 403 |
| A cache lifetime, a limit or a threshold | A rule of the recording or a sentence of a document is out of date |

Keep a list with one line per item: the item, whether it touches the library, and what is done about it.
That list becomes the table of the report.

## 3. Update the server and record

Run the runbook steps 6 and 7.
Pick the runs with the row of [Which run a fixture needs](../../../docs/200-development/065-fixture-runs.md#which-runs-a-situation-needs) for a new AzuraCast version.
Take over every fixture unless the list of step 2 proves every point that step 7 of the runbook asks for before only some fixtures change, and then show each point in the pull request.
An operation that the recorder reports as invalid is a finding, not noise: a capture that finds no value means that the answer lost a field, so the list needs another source for that value and the model may need a patch.
The payload capture refuses a station with listeners: stop the listeners of the history as its page says, and wait until the server counts none.

### Check the known bugs again

The issue "Track the bugs of AzuraCast that affect the client" lists the bugs of the server that this library or its users meet.
Try each of its open rows again on the updated server:

```bash
gh issue list --search "Track the bugs of AzuraCast in:title"
```

A bug that the release fixed can leave a workaround in the code, the scripts or the documents, so search for the texts that describe it and correct them.
Remove a workaround only after a test on the new version shows that nothing needs it, and try a bug of a new installation on a fresh install.

## 4. Review the fixtures by their shape

Each fixture holds its body on one line, so `git diff` shows nothing useful.
Compare the old and the new body of every changed fixture by the paths of their properties and the JSON types of their values, not by their text.
Put every difference into one group:

| Group | Example | What to do |
|---|---|---|
| **Release** | A new property, a property that is gone, a value in another form | It must be on the list of step 2; fix the model, the client or the recorder list |
| **Live value** | Times, listener numbers, the song of now playing, a nullable field that is set in one run and empty in the next | Nothing |
| **Server state** | A file or a record that neither the seed nor the list created, a log that the server has not written yet, data from your own manual calls | Restore the state and record again, or keep the committed fixture when the new one is thinner |
| **History** | Reports that count more visits because more history runs fall into the range | Nothing, but check the documents that quote those numbers |

Search the new fixtures for the names, paths and unique IDs of files that the seed does not create: an earlier run can leave them on the server, and they reach the media list, the exports, the on-demand list, the requests and the history.
A song ID comes from the artist and the title, so it does not tell a stray file from a seed track; use the unique ID of the file.

## 5. Fix the library

- Fix a model by a patch of [patches.yml](../../../openapi/patches.yml) with its evidence (file, lines, commit, fixture) or by a generator rule, never in a `*.g.cs` file, and run the generator.
- Give a new enum value, or a new enum without a description, its sentence in [EnumTexts.cs](../../../tools/AzuraCast.NET.ModelGenerator/EnumTexts.cs), written from the AzuraCast source of the new release, and remove the sentence of a value that is gone: the generator stops until the table fits the document.
- Change the recorder list when a value that it captured has gone, and record again.
- Change a test whose expected value is data of the version, such as the release that the update status answers or the number of examples of the document.
- A fixture that the recorder cannot write, such as the live feed of now playing, is captured outside the recorder: capture the live feed again from the new server with [Capture the live feed](../../../docs/200-development/125-capture-the-live-feed.md).

## 6. Ask the owner

These choices are the owner's; ask each with its options, their consequences and a recommendation first:

- Removing support for the old version that the new one no longer needs, such as a converter or a generator rule that existed only for answers of the old server.
- Every break of the public API that the pack of the runbook reports, such as a type or member that goes away: a new AzuraCast version [may carry a breaking change](../../../docs/000-handbook/135-library-api.md#compatibility), but the owner decides before it goes into `CompatibilitySuppressions.xml`.
- A fixture that stays from the old version.
- Where a change that is not part of the upgrade goes, such as a fix of a script that the run found: its own pull request is the default.
- A change of an issue.

## 7. Documents, check and pull request

Run the runbook steps 8 to 12.
Step 9 packs the library against the last release: look yourself for what [the pack does not see](../../../docs/000-handbook/135-library-api.md#compatibility), above all a property that became nullable or `required`, because a regenerated model changes both often.
Leave the baseline at the last release, because only [a release raises it](../../../docs/500-operations/025-releases.md#raise-the-api-baseline).
For step 10, every mention of the old version needs a decision: keep a record of that version or of a run, an example and test data, and change what is left.
The issue forms, pages, remarks and comments name no version, so find their claims about the server by the changed files of step 5, as step 10 says.
Update the **Last run** line of the runbook.

The body of step 12 also names the changes outside the document, and as call-outs those of the public API.
Then wait for the two checks of the pull request ([the gate of main](../../../docs/500-operations/005-ci.md#the-gate-of-main)) and run the review loop of [code review](../../../docs/000-handbook/060-code-review.md).

## 8. Report

One table with every item of the release that touches the library or could:

| Item | Where it came from | Group | What was done |
|---|---|---|---|

Then the pull request links, the validation results, the fixtures that were kept and why, the owner's decisions, and what is still open.
A release of the package is a separate task: do not start one from this skill.
