---
title: The checks of the texts
type: reference
summary: The rules, parameters and exit codes of the documentation check, the conventions check and the checks of the pull request text, and the configuration of a project.
audience: [agent, human]
covers: [scripts/Test-Documentation.ps1, scripts/DocsCheck*.psm1, scripts/DocsCoverageCheck.psm1, scripts/Test-Conventions.ps1, scripts/Convention*.psm1, scripts/*Rule.psm1, scripts/CommentText.psm1, scripts/CSharpCodeView.psm1, scripts/CheckConfiguration.psm1, scripts/PathGlob.psm1, scripts/PullRequestCheck.psm1, scripts/AttributionCheck.psm1, scripts/FrameworkFirstCheck.psm1, scripts/TitleLengthCheck.psm1, scripts/Test-Attribution.ps1, scripts/Test-FrameworkFirst.ps1, scripts/Test-TitleLength.ps1, scripts/Test-DocumentationCoverage.ps1, .githooks/pre-commit]
last_reviewed: 2026-12-24
status: current
---

# The checks of the texts

These checks read the texts and the comments of the repository, which no compiler looks at.
They need git and PowerShell 7.4 or later, and they run from the root of the repository.
Each one exits with 0 when it is clean, with 1 when it has findings and with 2 when it was called wrongly or could not run.
A parameter that the conventions check does not know ends it with 1, because PowerShell refuses the call before the script starts.

| Check | Reads | Command |
|---|---|---|
| [Documentation](#the-documentation-check) | Every Markdown file | `pwsh scripts/Test-Documentation.ps1` |
| [Conventions](#the-conventions-check) | The changed lines of every text file | `pwsh scripts/Test-Conventions.ps1` |
| [Pull request text](#the-checks-of-the-pull-request-text) | The title, the text and the commits of a pull request | Four scripts, only on GitHub |

The scripts of these checks and their tests hold nothing particular to the project.
That stands in its [configuration](#the-configuration).

The tests are in [tests/scripts/](../../tests/scripts/), one folder for each script or module, and [tests/githooks/test.sh](../../tests/githooks/test.sh) tests the hook.
They need [Pester](https://pester.dev/) 6:

```bash
pwsh -NoProfile -Command "Invoke-Pester tests/scripts"
bash tests/githooks/test.sh
```

## The documentation check

[scripts/Test-Documentation.ps1](../../scripts/Test-Documentation.ps1) enforces the [documentation standard](../000-handbook/030-documentation.md) on every tracked or untracked, not ignored Markdown file.
A finding is printed as `<path>:<line>: [<rule>] <message>`.

| Parameter | Meaning |
|---|---|
| `-Root` | The root of a checkout, by default the current directory |
| `-WriteIndex` | Writes the generated part of the [index](../README.md) instead of checking |
| `-FixSentences` | Puts each sentence of a reported line on its own line instead of checking |

| Rule | Finds |
|---|---|
| `links` | A relative link to a missing file or folder, a link in the wrong letter case, one that leaves the repository, or an anchor that no heading has. Links to the web are not opened, and links with another scheme (`mailto:`, `xref:`) and the tabs of DocFX (`#tab/<id>`) are skipped |
| `front-matter` | A document under `docs/` without its front matter, with a missing, unknown or repeated key, with a value outside the standard, with a title unlike its heading, or with a review date in the future. Front matter in a file of the root |
| `numbering` | A folder of `docs/` that is not named `NNN-name` or has another name than its fixed number, a page of a numbered folder that is not named `NNN-name.md`, a number that two pages of a folder share, and a document that lies directly in `docs/` |
| `sentences` | A line of prose with more than one sentence, and a waiver without a reason or without a line that needs it |
| `line-length` | A line over 400 characters, except in tables, code and the `covers` line of the front matter |
| `size` | [AGENTS.md](../../AGENTS.md) over 8192 bytes or any other file over 25600 bytes. The generated part of the index does not count |
| `dash` | An em dash or an en dash |
| `hard-rules` | More than twelve hard rules in `AGENTS.md` |
| `index` | A generated part of `docs/README.md` that is missing or out of date |

Some files are treated differently:

- The pages of `300-guides/`, `800-plans/` and `900-templates/` need no number.
- A document of the type `history` stays as it was written, so its dashes, sentences, lines and size are not checked.
- A translated Markdown file keeps the dashes of its language only when `documentation.exclude` of the [configuration](#the-configuration) names it, which takes it out of the whole documentation check.
- The front matter of a template is checked for its form and its required keys, and not for its values.
- The pages of a site in `docs/site/` may add the key `uid` and keys that start with an underscore, and they need no number.

A line that must hold two sentences, such as a quotation, has a waiver above it:

```text
<!-- docs-check: allow-sentences - <reason> -->
```

The index lists each document with its title and summary between these two lines, and everything outside them is written by hand:

```text
<!-- docs-index:start -->
<!-- docs-index:end -->
```

## The conventions check

[scripts/Test-Conventions.ps1](../../scripts/Test-Conventions.ps1) reports the lines that a change adds or modifies and that break a rule of the [handbook](../000-handbook/000-overview.md).
Older lines are left alone, so a repository can switch the check on before it has corrected every file.

| Parameter | Meaning |
|---|---|
| `-Path` | A checkout, by default the current directory |
| `-Base` | The commit or branch to compare with, by default `origin/main`, or `main` in a [repository without a remote](030-local-check.md#the-base) |
| `-Staged` | The staged lines against `HEAD`, as the [hook](#the-pre-commit-hook) needs them |
| `-File` | Only these files |
| `-All` | Every line of every file |

| Rule | Finds | In |
|---|---|---|
| `plan-rationale` | A comment that names a step of a plan as its reason | The files in the list at the top of [CommentText.psm1](../../scripts/CommentText.psm1): code, scripts, styles, the files of a build and the settings files of Git and the editors |
| `user-text-semicolon` | A semicolon in a text that a person reads: the message of an exception, of a log method or of an analyser, the [messages of a script or a hook](#the-messages-that-the-semicolon-rule-reads), and the section `[Unreleased]` of the changelog outside code blocks, code spans and entities | The code that [UserTextSemicolonRule.psm1](../../scripts/UserTextSemicolonRule.psm1) reads, scripts, `.githooks/`, `CHANGELOG.md` |
| `comment-semicolon` | A semicolon in a comment and code that is commented out, except inside backticks, entities, code tags and examples. The reason in the attribute of a suppression, in a `.cs` file and a PowerShell script, counts as a comment | The files that `plan-rationale` reads |
| `editorconfig-reason` | A diagnostic or a category of diagnostics with the severity `none` without a comment that gives the reason, and a reason that calls the rule doubled without naming the rule that stays on | `.editorconfig` |
| `dash` | An em dash or an en dash, except in the Russian, Ukrainian and Chinese [message files](#the-message-files-that-may-hold-dashes) | Every text file except Markdown, which the documentation check covers |
| `waiver-reason` | A waiver without a reason or for an unknown rule | Every text file |

These rules are off until the [configuration](#the-configuration) switches them on:

| Rule | Finds | In |
|---|---|---|
| `xml-remarks` | A `<remarks>` tag | Code with XML documentation |
| `xml-param-restates` | `<param>` and `<typeparam>` tags that only repeat the name | Code with XML documentation |
| `title-case` | A label of the interface with a lower-case word that Title Case capitalises. A capital on a short word, as in `Check For Updates`, is not reported | The English texts and the views of an interface |
| `link-first-mention` | The first mention of a file or folder of the repository without a link | Markdown except `CHANGELOG.md` |

A line that must break a rule carries a waiver, on the line itself or the one above it:

```text
conventions-check: allow <rule> - <reason>
```

A waiver without a reason silences nothing.

Build output, generated designer files, lock files, minified files, binary files and files over 5 MB are skipped.

### The messages that the semicolon rule reads

In a `.cs` file, the message of an exception is every string of the constructor call, also of a `new(...)` that a declaration or a `throw` gives its type.
A class whose name ends in `Exception` also gives it with `base(...)`, `this(...)` or its primary constructor.

Of a script or a hook the rule reads these texts and no other output:

- In PowerShell, the text of `throw` and the strings of `Write-Error`, `Write-Warning`, `Write-Host`, `Write-Output` and `New-StepResult`.
- In PowerShell, every string of the `::new` of an exception type, because the message can follow other arguments.
- In PowerShell, the first argument of `[Console]::Write` and `WriteLine` and of `AppendLine`.
- Of a text that `-f` puts together, the format and no value, and of a text that `+` puts together, every part.
- In a hook under `.githooks/`, the text of `echo`.

### The message files that may hold dashes

A message file is a `.resw`, `.resx`, `.json`, `.po`, `.xlf`, `.xliff`, `.yml`, `.yaml`, `.properties`, `.strings`, `.ftl` or `.arb` file.
It belongs to Russian, Ukrainian or Chinese when a folder of its path or its name before the extension is the locale, or the name ends with a dot or an underscore and the locale.
The locale can carry a region or a script, as in `zh-cn/Controls.resw`, `messages.uk-ua.json` or `app_ru.arb`.

## The checks of the pull request text

A repository on GitHub also has four scripts for the text that a pull request carries.

| Script | Refuses |
|---|---|
| `Test-Attribution.ps1` | An AI tool as an author in a commit message, the title or the text |
| `Test-FrameworkFirst.ps1` | A change of code without the line `Framework first: checked <what> - <why none fits>` or `Framework first: none needed - <reason>`, and a line of the first form that does not name the search of the repository |
| `Test-TitleLength.ps1` | A title that is longer than 72 characters once GitHub has added the number |
| `Test-DocumentationCoverage.ps1` | A change of a file in the `covers` of a document without a review of that document, and a changed document with its old `last_reviewed`, also when it was renamed as well. Of the two lines of the [documentation standard](../000-handbook/030-documentation.md#after-every-change), `Documentation: none needed - <reason>` waives every finding and `Documentation: not reviewed - <reason>` only the old date of a changed document. `--pending` only prints the findings while there is no text yet |

The rules behind them are in the page on [commits and pull requests](../000-handbook/040-commits-and-prs.md), the [working rules](../000-handbook/010-working-rules.md) and the [documentation standard](../000-handbook/030-documentation.md#after-every-change).

```bash
pwsh scripts/Test-Attribution.ps1 --title '<title>' --body-file <file>
pwsh scripts/Test-FrameworkFirst.ps1 --body-file <file>
pwsh scripts/Test-TitleLength.ps1 --number <number> --title '<title>'
pwsh scripts/Test-DocumentationCoverage.ps1 --body-file <file>
```

The flags are `--base`, `--head`, `--root`, `--title`, `--body`, `--body-file`, `--author` and `--number`, each with a value.
A workflow passes the environment variables `PR_TITLE`, `PR_BODY`, `PR_AUTHOR`, `PR_NUMBER` and `PR_CHECK_ROOT` instead, and a flag wins over its variable.
The commits are those from the merge base with `origin/main`, or with `main` in a [repository without a remote](030-local-check.md#the-base), to `HEAD`, unless `--base` and `--head` name others.
Without `--head`, the documentation coverage looks at the working tree, so it also judges changes that are not committed yet.
A pull request of `dependabot[bot]` is not checked.

## The pre-commit hook

[.githooks/pre-commit](../../.githooks/pre-commit) runs the conventions check over the staged lines, and the documentation check when a Markdown file is staged.
It refuses the commit while one of them has findings.
Checks that only this project needs stand in `.githooks/pre-commit-project`, a `sh` script that runs last and refuses the commit with any exit code but 0.
The hook is switched on once in each clone:

```bash
git config core.hooksPath .githooks
```

A merge, a cherry-pick and a revert are not checked, because their lines were checked before.

## The configuration

`scripts/checks.json` belongs to the project and holds what is particular to it.
The file and every key may be missing, a key that starts with `$` is a comment, and an unknown key is an error.
A list holds globs relative to the root, in which `*` stays inside a folder, `**` crosses folders and `?` stands for one character.

| Key | Holds | Without it |
|---|---|---|
| `documentation.exclude` | The Markdown files that the documentation check skips | None |
| `documentation.unnumbered` | The documents that need no number, such as the pages of a published site | None |
| `conventions.rules` | The optional rules that are on | None |
| `conventions.exempt` | An object from a rule, or `*` for every rule, to the files that it skips | None |
| `conventions.diagnostics` | The sources of analysers, whose diagnostics are texts for people | None |
| `frameworkFirst.code` | The paths that count as code | `src/`, `tests/`, `tools/`, `samples/`, `scripts/` and the `Directory.*` files of a build |

```json
{
  "documentation": {
    "unnumbered": ["docs/300-guides/*.md"]
  },
  "conventions": {
    "$rules": "The labels of the interface are in Title Case",
    "rules": ["title-case"],
    "exempt": { "comment-semicolon": ["vendor/**"] }
  }
}
```
