---
title: Update the OpenAPI snapshot
type: runbook
summary: Compare the AzuraCast document with the snapshot in a dry run, open the pull request with the script, then record the fixtures, fix the models and clients it names and run the local check.
audience: [agent, human]
covers: [scripts/Update-OpenApiSnapshot.ps1, scripts/OpenApi*.psm1, .github/workflows/openapi-snapshot.yml, openapi/**]
last_reviewed: 2026-12-31
status: current
---

# Update the OpenAPI snapshot

Use this runbook when AzuraCast has released a new stable version, or to move the snapshot to another tag or branch.
The files of the snapshot, what the script does and its parameters are in [the OpenAPI snapshot](105-openapi-snapshot.md).
Follow it from the top; do not skip a check.
A coding agent follows it through the skill [upgrade-azuracast](../../.agents/skills/upgrade-azuracast/SKILL.md), which adds how to find the changes that the document hides and how to review the new fixtures.

**Last run:** every step, for the update from AzuraCast 0.24.4 to 0.24.5 on 2026-12-31, with only the fixtures of step 7 that hold the version or that the release reaches, and with the check of step 11 on GitHub.
[When the generator needs a correction](#when-the-generator-needs-a-correction) last ran for the update to 0.24.4 on 2026-12-30.

## Before you start

- PowerShell, the GitHub CLI signed in, the .NET SDK of [global.json](../../global.json) and the .NET 10 runtime, which the overlay tool needs, as the [setup](../200-development/005-setup.md) describes them.
- A clean checkout of `main`, because the script works in a temporary Git worktree of `origin/main`.
- A decision on the source: the newest stable release tag is the default, and AzuraCast `main` is rolling and carries fields that no stable server sends, so use it only on purpose.

## Steps

1. Compare the newest stable document with the snapshot, without a commit, push or pull request:

   ```bash
   pwsh scripts/Update-OpenApiSnapshot.ps1 -DryRun
   ```

   **Expect:** `up to date`, or the title and the body of the pull request written to a file that the output names.
   **Otherwise:** when it stops on a schema without a generator rule, read the message and add the rule ([model generator](../200-development/135-model-generator.md)) before you go on.
   When it stops on an enum value without a summary, write the sentence in [EnumTexts.cs](../../tools/AzuraCast.NET.ModelGenerator/EnumTexts.cs) from the AzuraCast source of the new tag, and remove the sentence of a value that is gone.
   When it stops on a property that looks like a secret, decide it in [SecretProperties.cs](../../tools/AzuraCast.NET.ModelGenerator/SecretProperties.cs) ([how a new property is decided](../200-development/135-model-generator.md#how-a-new-property-is-decided)).
   The script runs the generator of `origin/main`, so none of these corrections reaches it from your checkout: make the branch as [When the generator needs a correction](#when-the-generator-needs-a-correction) says, in place of step 3.
   When it stops with `dotnet tool restore failed`, fix the cause that the output of the restore names, such as a package source that cannot be reached, and run the step again.
2. Read the body: the version change, the summary and changelog of `oasdiff`, the patches that no longer match, the number of generated files that changed and the fixtures of changed operations.

   **Expect:** only changes that you can explain from the AzuraCast release.
   **Otherwise:** stop, and take the document of another tag with `-Ref <tag>`.
3. Skip this step when the daily run of the workflow has opened the pull request already.
   A run replaces the branch `openapi/update`, so it deletes the fixtures and fixes that somebody has pushed there.
   Otherwise run the script without `-DryRun`, or start the workflow [openapi-snapshot.yml](../../.github/workflows/openapi-snapshot.yml) with the optional input `ref`:

   ```bash
   pwsh scripts/Update-OpenApiSnapshot.ps1
   ```

   **Expect:** the branch `openapi/update` is pushed and a pull request is open or updated; the script never merges.
   **Otherwise:** the last `==>` line and the `Failed:` line show where it stopped; fix the cause and run the step again.
4. Check out the branch `openapi/update` in a worktree of its own and build it.
   Delete or update a local branch `openapi/update` of an earlier update first, because the worktree would hold its old state.

   ```bash
   git fetch origin openapi/update
   git worktree add .claude/worktrees/openapi openapi/update
   cd .claude/worktrees/openapi
   dotnet build AzuraCast.NET.slnx -c Release
   ```

   When the body says that the models are not generated, first remove each patch that has no match, or correct its target, and run the [model generator](../200-development/135-model-generator.md).
   A patch without a match usually means that AzuraCast fixed the defect.

   **Expect:** the build ends with 0 warnings.
   **Otherwise:** fix a model that fails by a patch of [patches.yml](../../openapi/patches.yml) or by a generator rule, never in a `*.g.cs` file.
5. Read what the release changed outside the document: its notes in the [`CHANGELOG.md`](https://github.com/AzuraCast/AzuraCast/blob/stable/CHANGELOG.md) of AzuraCast at the new tag, and the changed files of its backend:

   ```bash
   gh api "repos/AzuraCast/AzuraCast/compare/<old tag>...<new tag>" --jq '.files[].filename'
   ```

   Read the diff of every changed controller, entity and API class of `backend/src/` whose answer the library reads.

   **Expect:** a list of the answers that change although the document does not say so, such as an entity that writes itself with `jsonSerialize` and leaves out a property.
   **Otherwise:** the pull request body is not enough: it lists only the fixtures of operations that changed in the document, so it misses a change that the document does not describe.
6. Update the local AzuraCast to the new version ([Update the local AzuraCast to a new version](../200-development/115-update-the-server.md)).

   **Expect:** `GET /api/admin/updates` answers the new version as `current_release`.
   **Otherwise:** the stable channel does not offer the version yet; wait for its image.
7. Record every fixture and the webhook bodies again, with the runs that [Which run a fixture needs](../200-development/065-fixture-runs.md#which-runs-a-situation-needs) gives for a new AzuraCast version, and review them ([Record test fixtures](../200-development/055-record-fixtures.md#review-the-changed-fixtures)).
   Capture the live feed of now playing after them ([Capture the live feed](../200-development/125-capture-the-live-feed.md)).

   A release that reaches only some answers needs only their fixtures in the repository, because every other answer comes from code that the release left as it was.
   Take over less than everything only when all of this holds, and show each point in the pull request:

   - The list of step 5 names every changed file of the release, and you read the diff of each one, not only of the controllers.
   - No changed file builds the image or the database, such as the `Dockerfile`, a file that installs or configures a service of the container, a lock file of the dependencies or a new migration, because these change an answer without a change of `backend/src/`.
   - The two images hold the same system packages and services (`dpkg-query -W` in a container of each), because a rebuilt image can bring a newer package although no file of the release changed.
   - For every changed file of `backend/src/` you followed its callers to the answers that they reach, and the fixture of each such answer is recorded.
     Rule no caller out because a setting is off on the server: read in the source whether the class gets that setting where it runs.
   - The fixtures that hold the old version are recorded as well (`git grep -l "<old version>" -- tests/AzuraCast.NET.Tests/Fixtures`).
   - A full recording into a scratch folder differs from the committed fixtures only in live values, apart from the fixtures that you take over.
     Compare every file by the paths of its properties and the JSON types of their values, because the text of a fixture changes with every run.

   When one point stays open, take over every fixture.

   **Expect:** every operation of the recorder answers as before, and the fixtures change in the live values, in what the release notes and step 5 name, and in nothing else.
   **Otherwise:** a fixture that changed in another way is a change of the release that step 5 missed: fix the model by a patch or a generator rule, and the client where its behaviour changed.
   A fixture that holds something that neither the seed nor the list created, such as a file that an earlier run uploaded, comes from the state of the server: delete it on the server and record again.
8. Run the library tests and change the clients that they name:

   ```bash
   dotnet test --solution AzuraCast.NET.slnx -c Release
   ```

   **Expect:** every test passes, and the operations without a client method are exactly the ones in [uncovered-operations.txt](../../openapi/uncovered-operations.txt).
   **Otherwise:** a new upstream operation fails the contract tests until you list it in `uncovered-operations.txt` or implement it ([Add an endpoint](../200-development/155-add-an-endpoint.md)).
   A new or removed operation also changes the pinned counts ([Handle the coverage test](../200-development/155-add-an-endpoint.md#handle-the-coverage-test)).
9. Pack the library, which compares its public API with the last release ([the API baseline](../200-development/025-build-and-test.md#the-api-baseline)):

   ```bash
   dotnet pack src/AzuraCast.NET/AzuraCast.NET.csproj -c Release
   ```

   Leave `PackageValidationBaselineVersion` as it is, because the new version is not released yet.

   **Expect:** the pack passes, or each error follows from the AzuraCast release.
   **Otherwise:** undo a break that the release does not ask for.
   Record the others in `src/AzuraCast.NET/CompatibilitySuppressions.xml` with `-p:ApiCompatGenerateSuppressionFile=true`.
   List each one under `### Breaking` in [CHANGELOG.md](../../CHANGELOG.md) and on [the page of the version](../site/breaking-changes/index.md) for the site, except a new member of an interface, which goes under `### Added` ([compatibility](../000-handbook/135-library-api.md#compatibility)).
10. Update what still names the old version:

    ```bash
    git grep -n "<old version>"
    ```

    The issue forms, the pages, the remarks of the client interfaces and the comments of the code and of the scripts name no version, and a link to the source of AzuraCast points to its branch `stable` ([what the server does](../000-handbook/055-xml-documentation.md#what-the-server-does)).
    No search for a version finds their claims about the server, so find them by the list of step 5.
    For each changed file of the backend whose answer the library reads, search the pages, the remarks and the comments for the call or the behaviour that the file holds, and correct the claim that no longer holds.
    Keep a mention that records what a server of that version did on a given day, such as the reasons in `patches.yml`, unless the new recording shows something else.

    **Expect:** every remaining mention of the old version is a record of that version or of a run, an example or test data.
    **Otherwise:** change the mention that is left.
11. Run the local check on the committed state ([Run the local check](055-run-the-local-check.md)), or push the branch and let the pull request run it ([where the check runs](005-ci.md)).

    **Expect:** every step passes.
    **Otherwise:** fix what the output names and run it again.
12. Rewrite the body of the pull request by the sections of the [pull request template](../../.github/PULL_REQUEST_TEMPLATE.md), because the script wrote it before any of these steps: what the release changed for the library, the validation with its `Framework first:` line, the documents and the call-outs.

    **Expect:** the check of the pull request text passes.
    **Otherwise:** its log names the line that is missing.

## When the generator needs a correction

A new enum value, a new schema or a new secret needs a change of the generator that fits only the new document, so it cannot merge before the snapshot, and the script cannot open the pull request.
Make the branch by hand, with the same changes that the script makes:

1. Create the branch in a worktree of its own:

   ```bash
   git fetch origin main
   git worktree add -b openapi/update .claude/worktrees/openapi origin/main
   cd .claude/worktrees/openapi
   ```

2. Write the document of the new tag to [openapi/openapi.yml](../../openapi/openapi.yml), with LF line endings, and the commit of the tag, which the dry run prints, to [openapi/upstream-commit.txt](../../openapi/upstream-commit.txt):

   ```bash
   gh api "repos/AzuraCast/AzuraCast/contents/web/static/openapi.yml?ref=<commit>" -H "Accept: application/vnd.github.raw" > openapi/openapi.yml
   echo "<commit>" > openapi/upstream-commit.txt
   ```

3. Set `VersionPrefix` in [Directory.Build.props](../../Directory.Build.props) to the version of the document.
4. Correct the generator, and run it:

   ```bash
   dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release
   ```

   **Expect:** the last line counts the generated files.
   **Otherwise:** correct what the message names, and run it again.
5. Read the changes of the document with `git diff openapi/openapi.yml`, as step 2 of [Steps](#steps) reads the body.
   **Expect:** only changes that you can explain from the AzuraCast release.
   **Otherwise:** stop, and take the document of another tag.
6. Go on with the build of step 4 of [Steps](#steps), and push the branch and open its pull request with the label `area-models` when the runbook is done.

The daily run of the workflow fails until this pull request is open, and then it leaves the branch alone.

## Afterwards

- Merge the pull request as the [working rules](../000-handbook/010-working-rules.md#reviews-and-merges) say, and cut a release branch only after the snapshot is current ([releases](025-releases.md)).
- Update the **Last run** line of this runbook.
