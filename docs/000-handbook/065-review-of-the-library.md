---
title: Review of the library
type: rules
summary: What a review of this repository checks besides the general baseline - the AzuraCast API, the public API, Native AOT, serialisation and the reference site - and who asks for the automatic review.
audience: [agent, human]
last_reviewed: 2026-12-24
status: current
---

# Review of the library

These points complete the baseline of the [code review](060-code-review.md#baseline) for changes of the library.

## What to check

1. **Correct against the AzuraCast API.**
   A client method, a property of an entity and a value of an enum match the API: the path, the verb, the body, the response and the spelling of the JSON names.
   The library targets the newest AzuraCast release, so check against the API document of that version ([the OpenAPI snapshot](../500-operations/105-openapi-snapshot.md)).
2. **The design of the public API.**
   A new public type or member follows the names and shapes of the [library layout](075-library-layout.md), the [C# coding rules](110-csharp-coding.md) and the [XML documentation](130-csharp-libraries.md#xml-documentation) of a published library: the `AzuraCast` prefix, read-only collections and an XML summary.
   The pull request lists every change of the public API under *Call-outs*, also while the [compatibility rules](135-library-api.md#compatibility) are not in force, so the reviewer sees it.
3. **Registered types and no reflection.**
   A type that is read or written as JSON is registered in the matching context, and nothing new uses reflection ([JSON](120-csharp-json-aot-and-analysers.md#json-and-serialisation), [Native AOT](120-csharp-json-aot-and-analysers.md#native-aot-and-trimming)).
   A type that is not registered compiles and fails on its first use, so the reviewer looks for it.
4. **An effect on Native AOT or trimming is a call-out** of the pull request, because a consumer notices it only when they publish.
5. **The XML documentation reads well on the generated site** ([Build the API reference site](../200-development/045-api-reference-site.md)), because the build reports only that a text is missing.
6. **Attribution to an AI tool in the diff.**
   The check of the pull request text reads the title, the text and the commit messages only, so the review looks for it in the changed files and their comments ([attribution](040-commits-and-prs.md#attribution)).

## Who asks for the automatic review

Codex (`chatgpt-codex-connector[bot]`) reviews a pull request of the maintainer by itself when it opens.
For any other pull request that a person or an agent opened, the maintainer asks for the first review with the comment `@codex review`, so a contributor does not have to.
A coding agent that opens a pull request waits for the review of its head commit and answers it, before it calls the task done.
The [review loop](060-code-review.md#the-automatic-review-loop) holds the rest.
