---
title: C# rules for published libraries
type: rules
summary: Target frameworks, the public API and its compatibility, area folders and namespaces, full XML documentation, symbols that link to the source, and awaits in a library that others install as a package.
audience: [agent, human]
covers: [.editorconfig]
last_reviewed: 2026-12-24
status: current
---

# C# rules for published libraries

These rules apply to a library that is published as a package, on top of the general C# pages.
What binds the tests, the tools and the samples of its repository is in [a section of its own](#tests-tools-and-samples).
Its consumers are people who cannot change its code and who update when it suits them.

## Target frameworks

1. **The library targets the supported .NET versions that its consumers use,** and a page of the project names them.
   A version that has left support is dropped with the next release that may break something.
2. **An API that an older target lacks is added under the same name and signature,** so a call needs no `#if` and every target behaves the same.
   Take a maintained package for it first.
   A copy of our own names its source, its version and its licence, and a test compares it with the framework.
3. **Only a difference that nothing can remove goes behind `#if`,** as small as possible, and a test runs it on every target, because each branch is compiled for its own targets only.
   Every other path that a change touches is tested on every target framework too.
4. **The library is compatible with Native AOT and trimming** (`IsAotCompatible`), because a consumer cannot publish that way otherwise.
   A small application that uses the library and is published with Native AOT proves it, because the build of the library alone does not show every warning.

## Public API

1. **A public type exists because a consumer needs it.**
   Everything else is internal, since a public member can never be taken back without breaking somebody.
2. **The public types have names that do not collide,** with the prefix that a page of the project sets, because a consumer uses the library next to many others.
3. **A public type is not a struct** ([records and structs](100-csharp-language.md#records-and-structs)), except where a page of the project gives a reason.
4. **The [`CancellationToken`](110-csharp-coding.md#asynchronous-methods) of a public asynchronous method defaults to `default`,** so a caller that never stops a call leaves it out.
5. **Every `await` uses `ConfigureAwait(false)`** (CA2007), so a consumer that blocks on a call under a synchronisation context does not deadlock.
   The shared block of the [.editorconfig](../../.editorconfig) turns CA2007 off, so the project turns it on for the library folder below that block.
6. **The library logs nothing at `Error` that it also throws,** because the consumer reports the exception and would see it twice.
   Its events have one category, an ID and a name, so a consumer can filter them.

## Compatibility

1. **Before the first release the public API may change freely,** because nobody depends on it.
2. **From the first release on, a breaking change waits for the version that may carry one,** and the changelog lists it with what a consumer has to change.
   Removing a public member is one, and so is a change of a signature, a nullability, a default value or a target framework.
3. **A new member of a public interface counts as a breaking change only when consumers implement the interface in production.**
   Only their code stops compiling when a member is added.
   A page of the project says which interfaces those are.
4. **A change of the public API is a [call-out of the pull request](040-commits-and-prs.md#pull-requests),** so the reviewer sees it before a consumer does.

## Folders and namespaces

1. **The folders are area folders.**
   What belongs to one area of the product sits together, because a reader looks for a behaviour by its area.
2. **No kind folders** such as `Models/`, `Enums/` or `Interfaces/`.
   They would spread one area over several places and give a consumer one more `using` for each kind.
3. **No `Constants/` folder.**
   A constant that other types need sits in the type that owns the concept, where a consumer finds it.
4. **A namespace follows its folder** (IDE0130), below the root namespace that the project sets.

## XML documentation

The compiler writes the comments into the package, so they are part of the product.

1. **Every public member has a `<summary>`** (CS1591) of one short sentence that ends with a full stop.
2. **A public method documents every parameter and its result.**
   A caller reads them in the editor and has no code to look into, and the compiler reports a method that documents only some of its parameters (CS1573).
   RCS1141 also reports one that documents none, once the project turns it on for the library folder as it does CA2007.
3. **It documents every exception that a caller can expect,** in one order everywhere: the argument exceptions, those of the library from general to specific, the cancellation last.
4. **`<remarks>` states a default, a constraint or a permission that a caller needs,** and nothing that the summary already says.
5. **The order of the tags is** `<summary>`, `<param>`, `<returns>`, `<exception>`, `<remarks>`, `<example>`, `<seealso>`, so a reader finds the same fact in the same place.
6. **The same thing is worded the same way everywhere.**
   A page of the project holds the standard texts, for example for the cancellation token.
7. **The members of the class behind an interface carry `<inheritdoc/>`, and the class itself `<inheritdoc cref="IName"/>`,** so each text exists once.
   The class names its source, because MA0197 reports the plain form on a type.

## Symbols

1. **The package has symbols that lead a debugger to the source,** in a `.snupkg` with [Source Link](https://learn.microsoft.com/dotnet/standard/library-guidance/sourcelink), because a consumer steps into the library to understand a failure.
2. **The local check proves the links after the pack,** with the [NuGet package validation tool of Meziantou](https://www.nuget.org/packages/Meziantou.Framework.NuGetPackageValidation.Tool).
   A `PathMap` that renames the source files breaks every link, and neither the build nor the pack reports it.
   `.config/dotnet-tools.json` pins the tool, and it finds the `.snupkg` beside the `.nupkg`:

   ```bash
   dotnet tool run meziantou.validate-nuget-package artifacts/package/release/<package>.nupkg --rules Symbols --excluded-rule-ids 119
   ```

   A missing `.snupkg` fails it too.
   Rule 119 is off because it asks the server for each source file, which takes minutes and fails before the commit is pushed.
   So the tool does not notice a link to another commit or to a file that does not exist.

## Tests, tools and samples

1. **They follow the area folders and the namespaces of this page,** so a reader finds the same area in every project of the repository.
2. **They need no documentation comments and no prefix in their names,** because nobody installs them.
   The project turns CS1591 off for those of their folders that hold public types, below the shared block of the `.editorconfig`, because the compiler otherwise asks for a comment on every public member.
   A comment that they do have follows the general rules.
