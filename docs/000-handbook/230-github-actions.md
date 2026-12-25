---
title: GitHub Actions
type: reference
summary: Pitfalls of GitHub Actions and the gh command line and their solutions - what starts a run, files and artifacts, steps, Dependabot, releases and the cost of a job.
audience: [agent, human]
covers: [.github/workflows/**]
last_reviewed: 2026-12-24
status: current
---

# GitHub Actions

Each entry names what goes wrong and what to do instead.
The rules for a workflow are in the [working rules](010-working-rules.md#workflows).

## What starts a run

- **A push with the token of a run starts no other workflow,** and neither does a tag or a release that it creates.
  Call the other workflow with `workflow_call`, or start it with `gh workflow run`, which works with that token.
- **A pull request that a run opened with its token waits for an approval.**
  A person with write access starts its checks with *Approve workflows to run*.
- **A schedule, a comment and a start by hand need the workflow on the default branch.**
  A new workflow with only these events cannot be tried before its merge, so try its steps on their own.
- **A workflow with an action that the settings do not allow ends with `startup_failure`,** without a job or a log, and `gh` blames the workflow file.
  Compare its actions with *Settings*, *Actions* and *General* of the repository, or of its organisation when that sets the list, and ask the owner to allow the missing one.
- **GitHub switches a schedule off in a public repository after 60 days without activity.**
  *Actions*, the workflow and *Enable workflow* switch it on again.
- **A job that is skipped counts as passed for a required check.**
  Let the job run and end early instead.
- **A repeated run uses the commit and the workflow file of the first one.**
  A fix of the workflow needs a new run.

## Files and artifacts

- **`actions/upload-artifact` leaves out hidden files and folders.**
  Set `include-hidden-files: true` for a folder that needs them, after a look at what they hold.
- **An artifact forgets the executable bit.**
  Pack the files with `tar` first, or set the bit again after the download.
- **`actions/download-artifact` with a `pattern` makes a folder for each artifact only when several match.**
  A single match lands directly in `path`, so the paths change when one artifact goes away.
  Download by `name` into a folder of your own, which behaves the same each time.
- **The checkout holds one commit.**
  A step that reads the history or a tag needs `fetch-depth: 0`.

## Steps

- **A composite action passes each input as text.**
  A list arrives as one string, and `false` is a text that is not empty.
- **`./` in a workflow that other repositories call means the repository of the caller.**
  Such a workflow names its own actions with owner, repository and commit.
- **A failed command in the middle of a pipe is lost** unless the step sets `shell: bash`, which adds `pipefail`.
- **The text of an error can depend on the language of the system.**
  A test that compares a message of the system passes on a runner and fails on a machine in another language, so compare the kind of the error.
- **A step can be tried without a run.**
  Start its script in a container of the same system, with the environment that the step gets.

## Dependabot and gh

- **`exclude-paths` works for GitHub Actions and not for every other ecosystem.**
  Dependabot gives no warning, so look in the log of its run for a folder that it should have left out.
  Where it still reads that folder, name the folders to update in `directories` instead.
- **`exclude-paths` holds for version updates and not for security updates.**
  Close a security pull request for an excluded file, and raise the version where that file comes from.
- **Dependabot reads the workflows for `directory: "/"` and not the actions below `.github/actions/`.**
  Name each of those folders in `directories`.
- **`gh api` returns one page of a list.**
  Add `--paginate`, or a search over the result misses the rest.

## Releases

- **`gh release create` with files makes a draft, uploads them and publishes it last.**
  A run that uploads in a second command shows a release without its files in between.
- **An immutable release keeps its tag name for ever,** also after somebody deletes it.
  Check the files of the draft, because nothing can be corrected later.

## The cost of a job

- **A job on Windows or macOS costs a multiple of one on Linux.**
  Run there only what needs that system.
- **A cache can cost more than it saves.**
  A large one takes minutes to store each time its key changes, so measure the job with and without it and write the numbers down.
