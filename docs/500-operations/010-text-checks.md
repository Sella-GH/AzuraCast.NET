---
title: The checks of the texts
type: reference
summary: The rules, parameters and exit codes of the documentation, conventions and spelling checks and of the pull request text, and the configuration of a project.
audience: [agent, human]
covers: [scripts/Test-Documentation.ps1, scripts/DocsCheck*.psm1, scripts/DocsCoverageCheck.psm1, scripts/Test-Conventions.ps1, scripts/Convention*.psm1, scripts/*Rule.psm1, scripts/CommentText.psm1, scripts/CSharpCodeView.psm1, scripts/CheckConfiguration.psm1, scripts/PathGlob.psm1, scripts/Test-BritishSpelling.ps1, scripts/BritishSpelling*.psm1, scripts/british-spelling.json, scripts/PullRequestCheck.psm1, scripts/AttributionCheck.psm1, scripts/FrameworkFirstCheck.psm1, scripts/TitleLengthCheck.psm1, scripts/Test-Attribution.ps1, scripts/Test-FrameworkFirst.ps1, scripts/Test-TitleLength.ps1, scripts/Test-DocumentationCoverage.ps1]
last_reviewed: 2026-12-25
status: current
---

# The checks of the texts

These checks read the texts and the comments of the repository, which no compiler looks at.
They need git and PowerShell 7.6 or later, and they run from the root of the repository.
Each one exits with 0 when it is clean, with 1 when it has findings and with 2 when it was called wrongly or could not run.
A parameter that the conventions check or the spelling check does not know ends it with 1, because PowerShell refuses the call before the script starts.

| Check | Reads | Command |
|---|---|---|
| [Documentation](#the-documentation-check) | Every Markdown file | `pwsh scripts/Test-Documentation.ps1` |
| [Conventions](#the-conventions-check) | The changed lines of every text file | `pwsh scripts/Test-Conventions.ps1` |
| [Spelling](#the-spelling-check) | The prose of every changed file | `pwsh scripts/Test-BritishSpelling.ps1` |
| [Pull request text](#the-checks-of-the-pull-request-text) | The title, the text and the commits of a pull request | Four scripts |

The scripts of these checks and their tests hold nothing particular to the project.
That stands in its [configuration](#the-configuration).

The tests are in [tests/scripts/](../../tests/scripts/), one folder for each script or module, and [the hooks](050-hooks.md) have tests of their own.
They need [Pester](https://pester.dev/) 6:

```bash
pwsh -NoProfile -NonInteractive -Command "Invoke-Pester tests/scripts"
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
| `-Staged` | The staged lines against `HEAD`, as the [hook](050-hooks.md#the-pre-commit-hook) needs them |
| `-File` | Only these files |
| `-All` | Every line of every file |

| Rule | Finds | In |
|---|---|---|
| `plan-rationale` | A comment that names a step of a plan as its reason | The files in the list at the top of [CommentText.psm1](../../scripts/CommentText.psm1): code, scripts, styles, the files of a build and the settings files of Git and the editors |
| `user-text-semicolon` | A semicolon in a text that a person reads: the message of an exception, of a log method or of an analyser, the [messages of a script or a hook](#the-messages-that-the-semicolon-rule-reads), and the [unreleased section](#the-unreleased-section-of-the-changelog) of the changelog outside code blocks, code spans and entities | The code that [UserTextSemicolonRule.psm1](../../scripts/UserTextSemicolonRule.psm1) reads, scripts, `.githooks/`, `CHANGELOG.md` |
| `comment-semicolon` | A semicolon in a comment and code that is commented out, except inside backticks, entities, code tags and examples. The reason in the attribute of a suppression, in a `.cs` file and a PowerShell script, counts as a comment | The files that `plan-rationale` reads |
| `editorconfig-reason` | A diagnostic or a category of diagnostics with the severity `none` without a comment that gives the reason, and a reason that calls the rule doubled without naming the rule that stays on | `.editorconfig` |
| `dash` | An em dash or an en dash, except in licence texts and in the Russian, Ukrainian and Chinese [message files](#the-message-files-that-may-hold-dashes) | Every text file except Markdown, which the documentation check covers |
| `waiver-reason` | A waiver without a reason or for an unknown rule | Every text file |

These rules are off until the [configuration](#the-configuration) switches them on:

| Rule | Finds | In |
|---|---|---|
| `xml-remarks` | A `<remarks>` tag | Code with XML documentation |
| `xml-param-restates` | `<param>` and `<typeparam>` tags that only repeat the name | Code with XML documentation |
| `sentence-case` | A label of the interface with a capital after its first word, or without one at its start. An abbreviation, a name of `conventions.names` and the first word after a colon or a bracket are not reported | The English texts and the views of an interface |
| `project-file` | A build event, a target that replaces one of the build tools, a name with an underscore at its start that another build file owns, and an embedded file without its culture | The project files and the files that they import |
| `view-style` | A binding that is resolved only at run time, a set of themes without the one for high contrast, a style of a control that drops its default look, bold, italic or too small text, and the radius of a corner as a number | The views of a Windows application |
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
- In a hook under `.githooks/`, every quoted text of `printf` and `echo`.

### The unreleased section of the changelog

The section starts with a heading of any level that holds the word "Unreleased", such as `## [Unreleased]`, `## Unreleased` or `# 1.2.0 (Unreleased)`.
It ends with the next heading of the same or a higher level, so its subheadings belong to it.
Published entries are not read, because they stay as they were written.

### The message files that may hold dashes

A message file is a `.resw`, `.resx`, `.json`, `.po`, `.xlf`, `.xliff`, `.yml`, `.yaml`, `.properties`, `.strings`, `.ftl` or `.arb` file.
It belongs to Russian, Ukrainian or Chinese when a folder of its path or its name before the extension is the locale, or the name ends with a dot or an underscore and the locale.
The locale can carry a region or a script, as in `zh-cn/Controls.resw`, `messages.uk-ua.json` or `app_ru.arb`.
The files of another language that needs dashes are named under `conventions.exempt.dash` in the [configuration](#the-configuration), so that a dash in every other translation is still found.

A licence text keeps the dashes of its authors: every `.txt` file in a folder whose name ends with `licences` or `licenses`.

## The spelling check

[scripts/Test-BritishSpelling.ps1](../../scripts/Test-BritishSpelling.ps1) reports American spelling, against the rule to [write British English](../000-handbook/050-writing-style.md#language).
It reads each file that differs from the base as a whole, so it also reports a word that was there before the change.
A finding is printed as `<path>:<line>: british-spelling: '<word>' is American, write '<word>'`.

| Parameter | Meaning |
|---|---|
| `-Path` | A checkout, by default the current directory |
| `-Base` | The commit or branch to compare with, as for the conventions check |
| `-All` | Every file |

The words are in [scripts/british-spelling.json](../../scripts/british-spelling.json).
Some count only in some kinds of files or only in comments, because elsewhere they are a keyword, and its `nonEntries` are left out on purpose.

### What the spelling check reads

| File | Text |
|---|---|
| Markdown | The prose and the HTML comments, without code, the targets of links, a link text that is the path of its target, the attributes of HTML tags except `alt` and `title`, and the values of `covers` and `superseded_by` |
| `.txt` | The whole file |
| `.cs` | The comments and the string literals, without the code of interpolation holes and without the key or category that an attribute of serialisation, configuration, routing or suppression takes first |
| A PowerShell script and a hook under `.githooks/` | The comments and [the messages that the semicolon rule reads](#the-messages-that-the-semicolon-rule-reads) |
| A single-file component of the web | The comments, the text of the template and its plain `label`, `title`, `description`, `placeholder`, `help` and `alt` attributes, and each string of a script that holds two words |
| A view of an interface | The comments and the attributes that hold a text for people |
| `.resw` in a folder `en` or `en-gb`, or with the suffix `.en-gb` | Each `<value>` and `<comment>` of a text entry |
| `en.json` and `en-gb.json` or `en_gb.json` below a folder `locales` | The string values, never the keys |
| Every other file whose [comments are read](../../scripts/CommentText.psm1) | The comments |

Other languages and `en-us` are not read, because they are no British English.
Licences, notices about the work of others and `CODE_OF_CONDUCT.md` are not read, because they keep the wording of their authors: `LICENSE.md`, `OFL.txt`, `THIRD-PARTY-NOTICES.md`, `ThirdPartyNotices.txt` and each `.txt` file in a folder whose name ends with `licences` or `licenses`.
Neither are build output, generated files, migrations, `artifacts/`, `tests/fixtures/`, lock files, minified files and binary files.

An identifier keeps its spelling, so these are left out too:

- in a comment, a backtick span, `<c>`, `<code>`, `<example>`, the value of `cref`, `name`, `langword` and `href`, and the name after `.PARAMETER`
- the header of a `.resx` file that the designer writes, and in `.editorconfig` the first `##` line of a block, which quotes the title of a rule
- a word of an address or a path, a member or a file name (`value.color`), a variable, an option (`--color`), a placeholder, a value (`color="primary"`) and a command such as `Initialize-Module`

### A name that the spelling check reports

**Never apply the suggestions without reading each line.**
A string of code can hold a name that another program reads: `"Authorization"` is a header of HTTP, `"center"` is a tag of HTML, and others name a folder or a key, alone or in a longer text such as an expected log line.
With another spelling the request, the page or the path fails, and no compiler reports it.
The check cannot tell such a name from a text for people, so its finding warns for every string of code in place of a plain suggestion.
Such a name keeps its spelling and gets one of the exceptions below, with its reason.

### Exceptions of the spelling check

`spelling.exclude` of the [configuration](#the-configuration) takes whole files out, and `spelling.allow` keeps some words in some files.
A single line carries a waiver, on the line itself or the one above it:

```text
conventions-check: allow british-spelling - <reason>
```

A waiver without a reason silences nothing, and the conventions check reports it.

## The checks of the pull request text

Four scripts check the text that a pull request carries.
Only a repository on GitHub has `Test-FrameworkFirst.ps1` and `Test-TitleLength.ps1`, and the other two also serve [the commit-msg hook](050-hooks.md#the-commit-msg-hook) and [the local check](030-local-check.md#the-general-steps).

| Script | Refuses |
|---|---|
| `Test-Attribution.ps1` | An AI tool as an author in a commit message, the title or the text |
| `Test-FrameworkFirst.ps1` | A change of code without the line `Framework first: checked <what> - <why none fits>` or `Framework first: none needed - <reason>`, and a line of the first form that does not name the search of the repository |
| `Test-TitleLength.ps1` | A title that is longer than 72 characters once GitHub has added the number |
| `Test-DocumentationCoverage.ps1` | A change of a file in the `covers` of a document without a review of that document, and a changed document with its old `last_reviewed`, also when it was renamed as well. Of the two lines of the [documentation standard](../000-handbook/030-documentation.md#after-every-change), `Documentation: none needed - <reason>` waives every finding and `Documentation: not reviewed - <reason>` only the old date of a changed document. A colon or a dash in the place of the hyphen counts too. `--pending` only prints the findings while there is no text yet |

Where the gate is GitHub Actions, the workflow `.github/workflows/pull-request-text.yml` runs all four for each pull request and again after an edit of its title or text.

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
A text that keeps one regular expression busy for more than [a second](../000-handbook/300-powershell-code.md#web-calls-and-security) ends the check with exit code 2.
A pull request of `dependabot[bot]` is not checked.
The project can exempt further bots from single checks with `pullRequest.exempt` in the [configuration](#the-configuration).

## The configuration

`scripts/checks.json` belongs to the project and holds what is particular to it.
The file and every key may be missing, a key that starts with `$` is a comment, and an unknown key is an error.
A list holds globs relative to the root, in which `*` stays inside a folder, `**` crosses folders and `?` stands for one character.

| Key | Holds | Without it |
|---|---|---|
| `documentation.exclude` | The Markdown files that the documentation check skips | None |
| `documentation.unnumbered` | The documents that need no number, such as the pages of a published site | None |
| `documentation.commit` | `true` when [a commit](050-hooks.md#the-commit-msg-hook) has to hold the documents that cover its files | `false` |
| `conventions.rules` | The optional rules that are on | None |
| `conventions.exempt` | An object from a rule, or `*` for every rule, to the files that it skips | None |
| `conventions.diagnostics` | The sources of analysers, whose diagnostics are texts for people | None |
| `conventions.names` | The names that keep their capitals in a label, such as those of products and keys. Each one is spelled as the label spells it, and one of several words counts only as a whole | None |
| `frameworkFirst.code` | The paths that count as code | `src/`, `tests/`, `tools/`, `samples/`, `scripts/` and the `Directory.*` files of a build |
| `pullRequest.exempt` | An object from a check of the pull request text, or `*` for every one, to the logins of the bots that it skips besides `dependabot[bot]`. The checks are `attribution-check`, `documentation-coverage-check`, `framework-first-check` and `title-length-check`. A login has to end in `[bot]`, which GitHub gives to no person | None |
| `shell.exclude` | The shell scripts that another tool writes, such as the hooks of Git LFS. The step [Shell form](030-local-check.md#the-general-steps) skips them | None |
| `spelling.exclude` | The files that the [spelling check](#the-spelling-check) skips | None |
| `spelling.allow` | A list of objects with `path` (globs), `words` and `reason`: the words stay in those files. All three are required | None |
| `workflowPins.advisories` | A list of objects with `address`, `reason` and `date`: the [advisories](120-pins-of-the-actions.md#an-advisory-without-a-fix) that the project accepts for a pinned action. All three are required | None |

```json
{
  "documentation": {
    "unnumbered": ["docs/300-guides/*.md"]
  },
  "conventions": {
    "$rules": "The labels of the interface are in sentence case",
    "rules": ["sentence-case"],
    "names": ["Visual Studio"],
    "exempt": { "comment-semicolon": ["vendor/**"] }
  },
  "pullRequest": {
    "exempt": { "framework-first-check": ["example-release[bot]"] }
  },
  "spelling": {
    "allow": [{ "path": ["src/theme/**"], "words": ["color"], "reason": "The keys are spelled as the library spells them" }]
  }
}
```
