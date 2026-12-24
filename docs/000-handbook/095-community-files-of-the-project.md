---
title: Community files of the project
type: rules
summary: What the readmes, the issue forms, the code of conduct, the security policy and the credits of this repository hold, and the exceptions to the general rules.
audience: [agent, human]
covers: [.github/ISSUE_TEMPLATE/**, .github/PULL_REQUEST_TEMPLATE.md, README.md, src/AzuraCast.NET/README.md, SECURITY.md, CONTRIBUTORS.md, CODE_OF_CONDUCT.md, CHANGELOG.md]
last_reviewed: 2026-12-24
status: current
---

# Community files of the project

These rules complete the [community files](090-community-files.md) with what holds only in this repository.

## Links

**In a community file, a link to a guide leads to its address on the site, also where the other links of the file are relative** ([links](035-guides-and-the-site.md#links)), because the site shows the tabs, the alerts and the links to the reference.

## The readmes

1. **There are two readmes.**
   [README.md](../../README.md) is the one of the repository.
   The package readme [src/AzuraCast.NET/README.md](../../src/AzuraCast.NET/README.md) is for a user of the package, on nuget.org and on the [DocFX site](../site/index.md), and holds the installation, a first call, the list of the guides and the frameworks.
2. **The readme of the repository opens with a header block:** the name, one sentence, and the links to the documentation, the bug form, the feature form and the Discord server.
   The badges follow it, and then the order of the general rules.
3. **Code samples of the library live in the package readme and the guides, never in the readme of the repository,** so each one has a home that is kept up to date.
   The package readme holds the first call, and a guide holds the sample of its task.
4. **The AzuraCast version and the count of operations stay on the page that owns them,** the [endpoint coverage](../400-reference/065-endpoint-coverage.md), because both change with the snapshot.
5. **Until the first release the state says that no package is published and how to build from source,** and the first release replaces that with the command that installs the package.

## The changelog

**[CHANGELOG.md](../../CHANGELOG.md) already holds the section of the first version, without a date,** although the general rule keeps every entry under [Unreleased](090-community-files.md#the-changelog) until the release.
The first release has no earlier version to compare with, so its section names no single change, and the [release](../500-operations/025-releases.md#release) only adds the date.

## The issue forms

1. **The forms and their types are these:**

   | File | Type | For |
   |---|---|---|
   | [10-bug-report.yml](../../.github/ISSUE_TEMPLATE/10-bug-report.yml) | `Bug` | A call that fails or answers with wrong data, or a crash of the library |
   | [20-feature-request.yml](../../.github/ISSUE_TEMPLATE/20-feature-request.yml) | `Feature` | A new ability of the library: an option, a helper, a better shape of the API |
   | [30-api-coverage.yml](../../.github/ISSUE_TEMPLATE/30-api-coverage.yml) | `Feature` | An operation, field, value or parameter of the AzuraCast API that the library lacks |
   | [40-documentation.yml](../../.github/ISSUE_TEMPLATE/40-documentation.yml) | `Docs` | A page, a readme or an XML documentation comment that is wrong, missing or unclear |

   A new form takes a free number in the right place, and goes into this table and into [CONTRIBUTING.md](../../CONTRIBUTING.md).
2. **Each form assigns `Sella-GH` and sets no label,** because the reporter cannot know the area.
   This is an exception to the rule that the [type and the labels are set when the issue is created](020-issues-and-labels.md#types): the form sets the type, and the owner sets the area labels when sorting the issue.
3. **The first text of a form links the [chooser](https://github.com/Sella-GH/AzuraCast.NET/issues/new/choose) for the other kinds and [SECURITY.md](../../SECURITY.md) for a vulnerability,** so nobody reports one in public.
4. **The version of the library is the AzuraCast version with an optional fourth number** ([the version scheme](../500-operations/025-releases.md#the-version-scheme)), and before the first release a reporter names the commit instead.
5. **`config.yml` links the Discord server for support,** the discussions for ideas, the documentation index and the security policy.
   The Discord server is the support channel of the project, so a question about using the library goes there and not into an issue.
   A question that turns out to be a bug or a feature becomes an issue through its form.
6. **A link to a form is `https://github.com/Sella-GH/AzuraCast.NET/issues/new?template=<file>`.**
7. **In a form, one sentence per line binds the Markdown blocks and the descriptions written as a block (`|`),** because a value on one line shows as one paragraph anyway.

## The pull request template

**The [template](../../.github/PULL_REQUEST_TEMPLATE.md) has the sections of the [pull request rules](040-commits-and-prs.md#pull-requests) in their order, with the hints in HTML comments,** which GitHub does not show.
The check for an AI author reads the comments too, so a hint there never names one ([the checks of the pull request text](../500-operations/010-text-checks.md#the-checks-of-the-pull-request-text)).

## The code of conduct and the security policy

1. **[CODE_OF_CONDUCT.md](../../CODE_OF_CONDUCT.md) is the Contributor Covenant 2.1 word for word,** and its contact is the GitHub profile of the maintainer, `Sella-GH`.
2. **A vulnerability is reported in private with Report a vulnerability on the Security tab,** as [SECURITY.md](../../SECURITY.md) says ([reporting a vulnerability](080-security.md#reporting-a-vulnerability)).

## The credits

**[CONTRIBUTORS.md](../../CONTRIBUTORS.md) lists the maintainer, everyone with a merged pull request in the order of their first one, and in *Acknowledgements* the people who helped outside a pull request,** such as with testing, a report that led to a fix or a design.
Both kinds of help made the library what it is.
