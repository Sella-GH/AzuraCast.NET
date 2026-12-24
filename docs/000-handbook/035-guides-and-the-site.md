---
title: Guides and the site
type: rules
summary: How the guides and the pages of the DocFX site differ from other documents, with their links, alerts and tabs, and how their C# code is compiled in the tests.
audience: [agent, human]
covers: [docs/site/docfx.json, docs/site/toc.yml, tests/AzuraCast.NET.Documentation.Tests/**]
last_reviewed: 2026-12-24
status: current
---

# Guides and the site

These rules complete the [documentation standard](030-documentation.md) for the guides in [300-guides/](../300-guides/) and the hand-written pages in [docs/site/](../site/).
The DocFX site is where the guides are read, and [Build the API reference site](../200-development/045-api-reference-site.md) describes how it is made.

## Places and addresses

1. **`docs/site/` holds the pages of the site that are written by hand,** of the types `guide` and `reference`, and the rest of the site is generated.
   They follow the front matter and the writing rules like every document.
   A page that includes a file with `[!INCLUDE]` takes its `#` heading from that file.
2. **The site shows a guide at `/guides/<name>.html`.**
   [docfx.json](../site/docfx.json) maps the folder to that address, and [toc.yml](../site/toc.yml) sets the order.
   A new guide goes into the menu and into the list of the [package readme](../../src/AzuraCast.NET/README.md).
3. **A published guide keeps its name,** for the same reason that it carries [no number](030-documentation.md#where-documents-live).

## Links

1. **The readmes and the XML documentation link a guide by its address on the [site](https://azuracast-dotnet.github.sellara.dev/),** such as `https://azuracast-dotnet.github.sellara.dev/guides/handle-errors.html`, because the site shows its tabs, alerts and links to the reference.
   The site is published with each release of the newest release branch, so a new guide answers there from the next such release on.
2. **In every document the first mention of a type links the file of the type, except in a guide.**
   A guide links the page of the type in the API reference with an xref link, such as ``[`IAzuraCastClient`](xref:AzuraCast.Api.IAzuraCastClient)``, because that page tells its reader more than the source does.
   An xref link leads nowhere on GitHub, which is accepted.
3. **A guide links a file that the site does not build by its absolute address on GitHub,** another document included, because a relative link breaks on the site.
4. **Other files use only absolute links:** the release tracking of the analysers (`AnalyzerReleases.*.md`), the package readme, which is shown on nuget.org, and the issue forms ([rules for every file](090-community-files.md#rules-for-every-file)).
   Everywhere else a link to this repository is relative, because an absolute one shows `main` and not the branch or the fork of the reader.

## Alerts and tabs

1. **The second sentence of an alert gives the reason or the safe way,** and each sentence stands on a line of its own that starts with `> `.
   GitHub and DocFX both render that form.
2. **A tab group uses the DocFX syntax:** one `# [Bash](#tab/bash)` heading for each tab and a closing `---`.
   It offers the same thing in two forms: a command for Bash and for PowerShell, a setting in a configuration file and in code, or code that differs between .NET 10 and .NET 11.
3. **A tab has the same id on every page** (`bash`, `powershell`, `configuration`, `code`, `net10`, `net11`), so the site keeps the choice of the reader.
4. **Code blocks, alerts and tab groups stand directly under the heading of a step,** not inside a list item, because an indented block is easy to break.
   A short list for actions that need only text is allowed inside a step.

## C# code in a guide

1. **C# code in a guide and in the package readme is fenced as `csharp`, and it compiles.**
   The tests of [AzuraCast.NET.Documentation.Tests](../../tests/AzuraCast.NET.Documentation.Tests/) compile every such block on its own against the library of each target framework, so a breaking change of the API fails at the Markdown line of the block.
   `csharp` is the only tag for C#, and a `cs` or `c#` fence fails the test, so no block escapes it.
2. **A block sees the implicit usings of a web project (`Microsoft.NET.Sdk.Web`) and the placeholders of [GeneratedTrees.cs](../../tests/AzuraCast.NET.Documentation.Tests/GeneratedTrees.cs).**
   A name that is no placeholder yet needs a row in the placeholder table of that file in the same change, and the `using` lines of a block stay in the block, so that a reader can copy it.
   The source generator of System.Text.Json runs on every block, so a JSON context in a guide compiles.
3. **Errors and warnings fail the test,** except the unread parameter of a primary constructor (CS9113) in a skeleton class.
4. **A block in a tab `net10` or `net11` compiles on that framework only,** and a tab of another framework fails the test.
5. **A block that cannot compile by nature gets `<!-- not compiled: <reason> -->` on the line directly before its fence,** and a marker without a reason fails.
