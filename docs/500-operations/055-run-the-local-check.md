---
title: Run the local check
type: runbook
summary: Switch on the hooks, lint the scripts, run the local check with a push on the committed state, open the pull request and follow its two checks.
audience: [agent, human]
covers: [scripts/Invoke-LocalCheck.ps1, scripts/LocalCheckPush.psm1, scripts/Test-PowerShell.ps1, scripts/Invoke-ScriptTest.ps1, .githooks/**, .gitleaksignore, .github/workflows/pull-request.yml, .github/workflows/pull-request-text.yml]
last_reviewed: 2026-12-25
status: current
---

# Run the local check

Use this runbook to check a change on your machine before a push.
The full run of step 4 is optional, because GitHub runs the same checks for the pull request, and `git push -u origin HEAD` then replaces it.
Follow it from the top; do not skip a check.
What each check does and why it refuses is in [the local check](030-local-check.md), [the checks of the texts](010-text-checks.md) and [the check of the PowerShell scripts](020-powershell-check.md), and the steps and tools of this repository are in [CI and the local check](005-ci.md#the-local-check).

**Last run:** 2026-12-28, and for every pull request of the repository since 2026-12-11 until then.

## Before you start

- PowerShell 7.6 or newer, the .NET SDK with its runtimes, the linker of Native AOT, and for step 6 the GitHub CLI signed in, as the [setup](../200-development/005-setup.md) describes them.
- Docker, for a change that brings the part `dockerfiles`, and on Windows and macOS also for the part `linux`, because a skipped step blocks the stamp and the push ([CI and the local check](005-ci.md#the-steps-of-this-repository)).
- Your work is committed, because the check runs on the committed state and writes its stamp only for a clean working tree.

## Steps

1. Switch on the Git hooks once per clone:

   ```bash
   git config core.hooksPath .githooks
   ```

   **Expect:** no output, and a commit now runs [the two Git hooks](050-hooks.md).
   **Otherwise:** the hooks need `pwsh` 7.6 or newer on `PATH`; install it.
2. Lint and format the changed PowerShell scripts, or every one with `-All` ([which files are analysed](020-powershell-check.md#which-files-are-analysed)):

   ```bash
   pwsh scripts/Test-PowerShell.ps1 -Fix
   ```

   **Expect:** exit code 0.
   Commit the files that it reformatted, because step 4 checks the committed state.
   **Otherwise:** read the finding the output names and fix it; one that does not apply is suppressed in its function with the reason and the date ([the rules](020-powershell-check.md#the-rules)).
3. Run the Pester tests of the modules and scripts you changed ([a run by hand](080-script-tests-on-linux.md#a-run-by-hand)):

   ```bash
   pwsh scripts/Invoke-ScriptTest.ps1 -Folders tests/scripts/<module>
   ```

   **Expect:** no failed test.
   The local check in step 4 runs the test folders that the change reaches as well ([the test graph](090-choice-of-the-script-tests.md#the-test-graph)), unless they were [checked in this state](090-choice-of-the-script-tests.md#files-that-were-checked), so this step finds a failure sooner.
   **Otherwise:** fix the script or the test, and run the step again.
4. Run the local check on the committed state and push the branch when it passes:

   ```bash
   pwsh scripts/Invoke-LocalCheck.ps1 -Push
   ```

   For a layer of stacked pull requests, whose base is the branch below it, run this instead:

   ```bash
   pwsh scripts/Invoke-LocalCheck.ps1 -Base <parent branch> -Push
   ```

   The run chooses the parts and the test folders that the change against `origin/<base>` needs and prints them, for example `Parts: powershell, pester, linux (the change against origin/main)` ([which parts run](030-local-check.md#which-parts-run), [the parts of this repository](065-local-check-parts.md)).

   **Expect:** every step passes, the run writes the [stamp](030-local-check.md#the-stamp) of the commit and then pushes the branch with its upstream.
   **Otherwise:** fix the finding the failed step names, commit and run it again.
   A known and reviewed finding of the secret scan goes into [.gitleaksignore](../../.gitleaksignore) ([the secret scan](045-local-check-tooling.md#the-secret-scan)), and the history is never rewritten.
   The push is refused before the first step when `origin/<branch>` holds commits that your branch never had: look at them, take them over with a rebase or a merge, and run the check again ([the push](030-local-check.md#the-push)).
5. On the first push, open the pull request.

   **Expect:** the pull request shows the commit you checked as its head.
   **Otherwise:** push again, because the checks belong to one commit.
6. Follow the two checks of the pull request ([the gate of main](005-ci.md#the-gate-of-main)):

   ```bash
   gh pr checks <number> --watch
   ```

   **Expect:** *Pull request check* and *Pull request text* pass.
   **Otherwise:** open the log of the failed check.
   *Pull request check* only collects the results of [its jobs](005-ci.md#the-jobs-of-a-pull-request), so open the log of the failed *Local check* job, fix the finding that the failed step names and go back to step 4.
   For *Pull request text*, correct the title or the text on GitHub, which starts the check again, or a commit message, which needs a push.
   For a document to review, change it, commit and go back to step 4.
   A check that waits for an approval belongs to a pull request that a workflow opened or to one from a fork: read the changes, then approve the run on the pull request.

## Afterwards

- Run step 4 again for a commit that you add later.
- Name the result of the local check in the Validation section of the pull request.
