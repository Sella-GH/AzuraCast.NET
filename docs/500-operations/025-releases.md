---
title: Releases and backports
type: runbook
summary: Try a release, cut a release branch, publish the package and its site, publish the site again, backport a fix and deprecate a version with a serious fault.
audience: [agent, human]
covers: [.github/workflows/release.yml, .github/workflows/site.yml, .github/workflows/backports.yml, .github/workflows/ci.yml, scripts/Test-Release.ps1, scripts/ReleaseBranch.psm1, Directory.Build.props, src/AzuraCast.NET/AzuraCast.NET.csproj, CHANGELOG.md]
last_reviewed: 2026-12-25
status: current
---

# Releases and backports

Use this runbook to release the package and its site from a release branch and to carry a fix from `main` to a release branch.
Follow it from the top; do not skip a check.
The version scheme and the branches are in [The version scheme](#the-version-scheme).

**Last run:** 2026-12-25 for 0.24.3.1, a fix of the library alone: the release and its site on GitHub, and [Raise the API baseline](#raise-the-api-baseline).
The dry run on GitHub, the cut of a release branch and the way by comment of [Backport a fix](#backport-a-fix) last ran on 2026-12-24, for 0.24.3.
[Create the GitHub release by hand](#create-the-github-release-by-hand), [Publish the site again](#publish-the-site-again), [Deprecate a version with a serious fault](#deprecate-a-version-with-a-serious-fault) and the local way of the backport are **still untried**.

## The version scheme

The package version is the AzuraCast version that the OpenAPI snapshot comes from, so a consumer picks the package whose first three numbers match its AzuraCast server.
`VersionPrefix` in [Directory.Build.props](../../Directory.Build.props) holds it, and the update of the snapshot sets its first three numbers and drops a fourth ([the OpenAPI snapshot](105-openapi-snapshot.md)).
A change of the wrapper alone, released for the same AzuraCast version, raises a fourth number (`0.24.1.1`, `0.24.1.2`), so the next AzuraCast version keeps its number free.
There is no prerelease suffix, because a suffix sorts below the plain version and a fix would look older than the release it fixes.
The numbers are not semantic versions: the first three can change without a breaking change of the wrapper, and a breaking change shows only in the changelog.

`main` follows the newest AzuraCast release, so a fix for an older AzuraCast version can only be released from `release/<azuracast version>`, cut from `main` with the snapshot of AzuraCast's tag of that release.
Each release branch needs its own snapshot and recorded fixtures, and a fix that touches generated code may need regenerating on the branch instead of a plain cherry-pick.
Fixes land on `main` first and are backported.
[Test-Release.ps1](../../scripts/Test-Release.ps1) checks the branch, the tag, the changelog, nuget.org and the [API baseline](#the-api-baseline), and says whether the branch is the newest release branch, local or on `origin`, because the site shows one version and only a release from that branch publishes it.

## The API baseline

Every pack compares the public API with the release that `PackageValidationBaselineVersion` in [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) names ([what it finds](../200-development/025-build-and-test.md#the-api-baseline)).
The baseline is always the newest release below the version that the branch releases next:

| Next release | Baseline | What may break |
|---|---|---|
| A fix on a release branch, such as `0.24.3.1` | The release before it on that branch, such as `0.24.3` | Nothing, except [the rename in 0.24.3.2](../000-handbook/135-library-api.md#compatibility) |
| A new AzuraCast version, such as `0.24.4` | The last release of the older version, such as `0.24.3.1` | What `CompatibilitySuppressions.xml` records and the changelog lists under `### Breaking` |

A new AzuraCast version keeps the older baseline until it is released, so the suppressions show every break since the last release.
The release itself then becomes the baseline, and the suppressions start empty ([raise the API baseline](#raise-the-api-baseline)).

## Before you start

- Release only while [openapi/uncovered-operations.txt](../../openapi/uncovered-operations.txt) is empty, because no release script checks it; while it lists an operation, run only the dry runs of [Try a release](#try-a-release).
- A real release needs the [trusted publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) policy on nuget.org for [release.yml](../../.github/workflows/release.yml), which the maintainer sets up once.
  It also needs the variable `NUGET_USER` of the environment `release` with the name of the package owner on nuget.org.
  The name is no secret, and GitHub masks the value of a secret everywhere, which breaks each link in the logs that holds the same name.

## Try a release

1. Run the release conditions as a dry run on the current branch:

   ```bash
   pwsh scripts/Test-Release.ps1 -DryRun
   ```

   **Expect:** `Version: <version>, tag: v<version>, branch: <branch>, newest release branch: <True or False>, dry run: True`, with a warning for each condition that a real release would fail on (on `main` at least the branch).
   **Otherwise:** read the message; when it says that the version is not `<x.y.z>` or `<x.y.z.n>`, correct `VersionPrefix` in [Directory.Build.props](../../Directory.Build.props).
2. Run the local check with the part `package`, which packs:

   ```bash
   pwsh scripts/Invoke-LocalCheck.ps1 -Part auto,package
   ```

   **Expect:** `Local check OK.`, and the step `Package` names `AzuraCast.NET <version>`.
   **Otherwise:** fix the failed step first ([CI and the local check](005-ci.md)).
3. On GitHub, without a push to nuget.org: **Actions** > **Release** > **Run workflow**, on the branch to try, with **dry-run** ticked.

   **Expect:** the jobs `ci` and `verify` pass, and `publish` and `site` are skipped; the artifact `package`, which the job *Local check (Release build and package)* of `ci` uploads, holds the `.nupkg` and the `.snupkg`, and no job packs again.
   A dry run attests nothing and creates no GitHub release.
   **Otherwise:** read the failed job's log; a job of `ci` fails the same way the local check does with [the parts of that job](005-ci.md#the-jobs-of-the-ci-workflow), and `verify` runs only when all of them pass.

## Cut a release branch

Do this for each stable AzuraCast release the package covers.

1. On `main`, check that `VersionPrefix` holds the AzuraCast version of the snapshot, for example `0.24.1`, and that the snapshot comes from AzuraCast's tag of that release, not from AzuraCast's `main`.

   **Expect:** `VersionPrefix` in [Directory.Build.props](../../Directory.Build.props) is the AzuraCast version, and [openapi/upstream-commit.txt](../../openapi/upstream-commit.txt) names the commit of that tag.
   **Otherwise:** update the snapshot first ([update the OpenAPI snapshot](095-update-the-openapi-snapshot.md)) and cut the branch afterwards.
2. Create and push the branch:

   ```bash
   git switch main
   git pull
   git switch -c release/<azuracast version>
   git push -u origin release/<azuracast version>
   ```

   **Expect:** the branch exists on GitHub.
   **Otherwise:** if it exists already, release from it instead of cutting a new one.

## Release

1. On the release branch, in a pull request against it: move the entries under `## [Unreleased]` of [CHANGELOG.md](../../CHANGELOG.md) into a new section `## [<version>] - <YYYY-MM-DD>`, and raise the fourth number of `VersionPrefix` when the AzuraCast version was released before (`0.24.1` becomes `0.24.1.1`).
   At the end of the file, add the link `[<version>]: https://github.com/Sella-GH/AzuraCast.NET/releases/tag/v<version>` and let the link of `[Unreleased]` compare from `v<version>` to `HEAD`.
   Merge it once its checks pass.
   **Expect:** the pull request is merged and the branch holds the new section and version.
   **Otherwise:** fix what the local check reports in the same pull request.
2. Check the conditions without `-DryRun`:

   ```bash
   git switch release/<azuracast version>
   git pull
   pwsh scripts/Test-Release.ps1
   ```

   **Expect:** no `::error::` line and exit code 0.
   **Otherwise:** each error line says what to change; change it in a pull request against the branch.
   The script also asks nuget.org whether it has the version, so a version that was published before fails here, before anything is pushed or tagged.
3. **Actions** > **Release** > **Run workflow**, on the release branch, with **dry-run** not ticked.

   **Expect:** `ci`, `verify`, `publish` and `site` pass, the package appears on nuget.org within minutes, the tag `v<version>` exists, its GitHub release holds the `.nupkg` and the `.snupkg`, and the site shows the guides and the API reference of the branch; on a release branch older than the newest, `site` is skipped and the site stays as it was.
   **Otherwise:** if `NuGet/login` fails with 403 or "no matching policy", compare the policy on nuget.org with the job `publish` of `release.yml` and its environment.
   If the push step fails because the version exists, another run published it after the conditions were checked; the tag step has not run, so raise the fourth number and start again.
   Never delete or move a published tag.
   If the attestation fails, nothing is published yet: fix the cause and start the workflow again.
   If the tag or the GitHub release fails after the push, the package is out: [create them by hand](#create-the-github-release-by-hand) and do not run the job again, because its push fails on the existing version.
   If nuget.org took the `.nupkg` and the push step failed on the `.snupkg`, the package is out as well: push the `.snupkg` of the run with an API key of your own, then [create the tag and the release by hand](#create-the-github-release-by-hand).
   If only `site` fails, the package is out and only its site is missing: fix the cause and [publish the site again](#publish-the-site-again), without a new release.

## Create the GitHub release by hand

Do this only when the step `Tag the release` or `Create the GitHub release`, or the push of the `.snupkg`, failed after the package was out, within the 7 days that the run keeps its artifact.
The attestation covers the files of that run alone, so never pack again for the release.

1. If the tag is missing as well, create it on the commit of the run:

   ```bash
   git fetch origin
   git tag v<version> <commit of the run>
   git push origin v<version>
   ```

   **Expect:** the tag `v<version>` exists on GitHub.
   **Otherwise:** if it exists already, leave it as it is.
2. Download the package of the run and create the release:

   ```bash
   gh run download <run id> --name package --dir artifacts/release
   gh release create v<version> artifacts/release/AzuraCast.NET.<version>.nupkg artifacts/release/AzuraCast.NET.<version>.snupkg --verify-tag --title v<version> --notes "See CHANGELOG.md for what changed."
   ```

   Name both files in the one command, because a published release takes no other file.

   **Expect:** the release `v<version>` holds both files.
   On a release branch older than the newest, add `--latest=false`.
   **Otherwise:** if the artifact is gone, leave the release out, because a new pack has another hash than the attested one.
3. On the newest release branch, [publish the site again](#publish-the-site-again), because the failed job made the run skip it.

   **Expect:** the site shows the guides and the API reference of the branch.
   **Otherwise:** follow that section.

## Backport a fix

A fix lands on `main` first; this carries it to a release branch.

1. Locally:

   ```bash
   git switch release/<azuracast version>
   git pull
   git switch -c backport/<pull request number>-to-<azuracast version>
   git cherry-pick -x <commit of the fix on main>
   pwsh scripts/Invoke-LocalCheck.ps1 -Base release/<azuracast version> -Push
   gh pr create --base release/<azuracast version> --title "Backport #<pull request number> to release/<azuracast version>"
   ```

   **Expect:** the cherry-pick applies, and the local check passes and pushes the branch.
   **Otherwise:** resolve the conflicts by hand and continue with `git cherry-pick --continue`, or, if the fix does not fit the branch, write it anew for the branch.
2. Or on GitHub: comment `/backport to release/<azuracast version>` on the merged pull request, with nothing else on its first line.
   In Git Bash on Windows, write the comment into a file and send it with `gh pr comment <pull request number> --body-file <file>`, because the shell [rewrites a leading slash](../000-handbook/200-windows-tooling.md#git-bash).

   **Expect:** the [backport workflow](../../.github/workflows/backports.yml) answers with a comment and opens a pull request `[Backport] #<number> to release/<azuracast version>`.
   Both checks of that pull request [wait for an approval](005-ci.md#the-gate-of-main), so read its changes and approve the runs there.
   **Otherwise:** it comments the failure, usually a conflict; then do step 1.
   A skipped run means that the comment does not start with `/backport to release/`, or that its author is no owner, member or collaborator of the repository.
   A run that fails without a comment names the reason in its log.

## Publish the site again

The release publishes the site of its branch; publish it again when a guide, the package readme or a documentation comment changed on the newest release branch after its release, for example by a backport, or when the site job of a release failed.

1. **Actions** > **Site** > **Run workflow**, on the newest release branch.
   Never on `main` or an older release branch, because the site then documents a state that is not the newest package.

   **Expect:** `build` and `deploy` pass, and the site shows the change.
   **Otherwise:** a failed `build` fails as the part `site` of the local check does, so run `pwsh scripts/Invoke-LocalCheck.ps1 -Part site` on the branch and fix it in a pull request against the branch.

## Deprecate a version with a serious fault

Do this when a released version has a serious fault, because [such a version is marked as deprecated](../000-handbook/130-csharp-libraries.md#the-package).

1. Release the fix first, so that the deprecation can name the version that replaces the faulty one ([release](#release)).

   **Expect:** nuget.org lists the fixed version.
   **Otherwise:** follow that section.
2. On nuget.org, sign in as an owner of the package, open **Manage packages** for `AzuraCast.NET` and choose **Deprecation** ([how a package is deprecated](https://learn.microsoft.com/en-us/nuget/nuget-org/deprecate-packages)).
   Select the faulty versions, the reason for a critical bug or **Other**, the fixed version of `AzuraCast.NET` as the alternate package and a message that says what the fault is, then save.

   **Expect:** nuget.org shows each selected version as deprecated, with the reason, the message and the alternate version.
   **Otherwise:** follow the page of Microsoft, because only an owner of the package can deprecate a version.
3. Check what a consumer sees, in a project that references a faulty version:

   ```bash
   dotnet list package --deprecated
   ```

   **Expect:** the list names `AzuraCast.NET` with the reason and the alternate version.
   **Otherwise:** wait some minutes, restore the project again and repeat the command.

## Raise the API baseline

Do this after every release, once nuget.org lists the version, because the restore cannot download it earlier.
It takes one pull request against the release branch and one against `main`.
Leave `main` out when its baseline is a newer version, as after a fix for an older AzuraCast version.

1. Set `PackageValidationBaselineVersion` in [AzuraCast.NET.csproj](../../src/AzuraCast.NET/AzuraCast.NET.csproj) to the released version.
   On `main`, set `VersionPrefix` in [Directory.Build.props](../../Directory.Build.props) to it as well when it is lower, because the pack refuses an assembly that is older than its baseline (`CP0003`).
   The next update of the snapshot drops the fourth number again.

   **Expect:** `dotnet restore AzuraCast.NET.slnx` passes.
   **Otherwise:** `NU1102` says that nuget.org does not list the version yet, so wait some minutes and restore again.
2. Drop the suppressions that the release settled:

   ```bash
   dotnet pack src/AzuraCast.NET/AzuraCast.NET.csproj -c Release -p:ApiCompatGenerateSuppressionFile=true
   ```

   **Expect:** `src/AzuraCast.NET/CompatibilitySuppressions.xml` does not exist or holds no `<Suppression>`, and then you delete it.
   After 0.24.3.2, also delete [the exception for its rename](../000-handbook/135-library-api.md#compatibility) and its lines in [PackageSuppression.psm1](../../scripts/PackageSuppression.psm1) and in the tests of the module.
   On `main` it keeps the entries of changes that the release does not hold.
   **Otherwise:** an entry on the release branch means that the branch has changed since the release, so compare the entry with the [compatibility rules](../000-handbook/135-library-api.md#compatibility).
3. Run the local check and open the pull request.

   **Expect:** the steps `Pack Release` and `Package` pass.
   **Otherwise:** the log names the break or the suppression.
   `CP0003` means that `VersionPrefix` is lower than the baseline, which no suppression may hide.

When this is forgotten, `Test-Release.ps1` refuses the next release and names the version to set.

## Afterwards

1. Verify both files of the GitHub release ([verify the package](../300-guides/verify-the-package.md)).

   **Expect:** both `gh attestation verify` commands end with exit code 0.
   **Otherwise:** open the attestation that the log of the step `Attest the build provenance` links, and compare the SHA-256 of each release file with the one of its subject there; a difference means that the release holds other files than the run built.
2. Check that the release branch's [CHANGELOG.md](../../CHANGELOG.md) section and the package on nuget.org name the same version.

   **Expect:** both name `<version>`.
   **Otherwise:** the release is wrong; do not move the tag, raise the fourth number and release again.
3. Bring the changelog section of a release to `main` as well, so `main` keeps the full history.

   **Expect:** `main` holds the section `## [<version>]`.
   **Otherwise:** open a pull request against `main` that adds it.
4. [Raise the API baseline](#raise-the-api-baseline) on the release branch and on `main`.

   **Expect:** both name the released version, or `main` a newer one.
   **Otherwise:** follow that section.
5. Update the **Last run** line of this runbook.

   **Expect:** it names the date and what was run.
   **Otherwise:** none, the line is a record only.
