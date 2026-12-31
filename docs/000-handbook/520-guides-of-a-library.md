---
title: Guides of a library
type: rules
summary: How the guides of a .NET library link its API reference, how its readme and XML documentation link the guides, and how the C# blocks of the guides are compiled in the tests.
audience: [agent, human]
covers: [docs/site/api/index.md, tests/CodeRules.GuideBlocks/**]
last_reviewed: 2026-12-27
status: current
---

# Guides of a library

These rules complete [Guides and the site](510-guides-and-the-site.md) for a library, whose site also shows the reference that DocFX generates from the XML documentation comments.

## Links to the reference and to the guides

1. **A guide links a type with an xref link,** such as ``[`IClient`](xref:Sample.IClient)``, and not the file of the type, because the page of the reference tells its reader more than the source does.
   The link leads nowhere on GitHub, which is accepted.
   A wrong name fails the build of the site.
2. **The XML documentation links a guide by its address on the site,** because an editor shows the comment without the repository beside it.
3. **The readme of the package uses only absolute links,** because the site of the package registry shows it too ([community files](090-community-files.md#rules-for-every-file)).
4. **The start page of the reference, `docs/site/api/index.md`, names the types to start from, each with the guides that use it,** because the generated list of namespaces gives no order.

## C# code in a guide

1. **C# code in a guide and in the readme of the package is fenced as `csharp`, and it compiles.**
   The tests compile every such block on its own against the library, so a breaking change of the API fails at the line of the block and not at a reader.
   A `cs` or `c#` fence fails the tests, because its block would escape them.
   So does a tag with something directly behind it, such as `csharp{1}`.
   A block in a quote or an alert fails for the same reason, so it stands outside.
2. **A block keeps its own `using` lines,** so that a reader can copy it.
   It needs none for the implicit usings of a web project, because the tests add them.
3. **A name that a block uses and does not declare is a placeholder, and has a row in `Placeholders.cs` of the tests,** which the same change adds.
   A list in one place shows which names a reader has to know.
4. **An error and a warning fail the tests,** because a reader who copies the block would get them too.
   The one exception is the unread parameter of a primary constructor (CS9113), which a class that shows only its outline cannot avoid.
5. **A block in a tab such as `net10` compiles on that framework only,** and a tab of a framework that the tests do not have fails, because nothing would compile its block.
6. **A block that cannot compile by nature gets `<!-- not compiled: <reason> -->` on the line directly before its fence.**
   A marker without a reason fails, because nobody could later say whether it is still needed.

[The tests of the C# blocks](../500-operations/180-documentation-site.md#the-tests-of-the-c-blocks) lists the files of these tests.
