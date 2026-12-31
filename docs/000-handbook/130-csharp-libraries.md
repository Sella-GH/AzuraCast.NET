---
title: C# rules for published libraries
type: rules
summary: Target frameworks, the public API and what breaks it, folders and namespaces, full XML documentation, the package, and symbols that link to the source in a library that others install.
audience: [agent, human]
covers: [.editorconfig]
last_reviewed: 2026-12-25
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
   It names the library as a [`TrimmerRootAssembly`](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/prepare-libraries-for-trimming), because the trimmer otherwise analyses only what the application calls, and it is published for every target framework.
   Its calls prove that the published code also works.

## Public API

The shared settings report a breach of MA0053, CA1021, CA1045 and S2339 only for the code below [src/](../../src/), because a test or a tool has no consumer.

1. **A public type exists because a consumer needs it.**
   Everything else is internal, since a public member can never be taken back without breaking somebody.
2. **The public types have names that do not collide,** with the prefix that a page of the project sets, because a consumer uses the library next to many others.
3. **A public class is `sealed` (MA0053) and no member is `virtual`, unless a use is written down,** because opening a class later breaks nobody and [closing one does](https://learn.microsoft.com/en-us/dotnet/core/compatibility/library-change-rules).
4. **A public type is not a struct** ([records and structs](100-csharp-language.md#records-and-structs)), except where a page of the project gives a reason.
5. **The [`CancellationToken`](250-csharp-async.md#signatures) of a public asynchronous method defaults to `default`,** so a caller that never stops a call leaves it out.
6. **No parameter is `ref`, and `out` stands only in a `Try` method** (CA1021, CA1045), because [both are hard to call right](https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/parameter-design).
   A public `Try` method has a twin that throws, because a caller that expects success wants to learn why it failed.
7. **A `public const` holds only a value that can never change** (S2339), because the compiler copies it into the program of the consumer, which keeps the old value until its next build.
   Everything else is a `static` property.
8. **Every `await` uses `ConfigureAwait(false)`** (CA2007), so a consumer that blocks on a call under a synchronisation context does not deadlock.
   The shared block of the [.editorconfig](../../.editorconfig) turns CA2007 off, so the project turns it on for the library folder below that block.
9. **The library offers an operation in the form that it really has.**
   An asynchronous method that only [runs a synchronous one on another thread](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/async-wrappers-for-synchronous-methods) occupies a thread while it promises that it does not.
   A synchronous one that [blocks on an asynchronous one](https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/synchronous-wrappers-for-asynchronous-methods) can deadlock in the program of a consumer.
   Only the consumer knows its threads, so it decides.
10. **A static member is safe for several threads at once, and an instance is not, unless there is a need,** because [locks cost time and can deadlock](https://learn.microsoft.com/en-us/dotnet/standard/threading/managed-threading-best-practices), and in most programs one thread at a time uses an object.
11. **A member that cannot work after `Dispose` begins with `ObjectDisposedException.ThrowIf`,** because a consumer cannot look up [which object inside the library](260-csharp-errors.md#releasing-what-an-object-holds) would throw otherwise.
12. **The library logs nothing at `Error` that it also throws,** because the consumer reports the exception and would see it twice.
13. **Each class logs under [its own category](https://learn.microsoft.com/en-us/dotnet/core/extensions/logging/library-guidance),** and every event has an ID and a name, so a consumer can filter one part of the library.
    The documentation of the library names the prefix that all its categories share.
14. **A public constructor or method takes an `ILoggerFactory` and no `ILogger<T>`,** because the second one names a class for ever, and a new class that logs would then change the public API.
15. **A registration method can be called twice and replaces nothing** (`TryAddSingleton`, `TryAddEnumerable`), because a second copy of a handler runs twice, and the application may have registered a service of its own before.
    A test calls each registration method twice.
16. **A library keeps to `MaxResponseContentBufferSize` of the `HttpClient` that it was given, also where it reads the stream itself,** because the consumer set the [limit for an answer](080-security.md#outside-input) there.

## Compatibility

1. **Before the first release the public API may change freely,** because nobody depends on it.
2. **From the first release on, a breaking change waits for the version that may carry one,** and the changelog lists it with what a consumer has to change.
   These changes are breaking:

   - A public member is removed or renamed, or its signature, its nullability, a default value or the name of a parameter changes.
   - A target framework or a dependency is removed, or the assembly is renamed.
   - A correct caller sees other behaviour: a narrower range of accepted input, another result or order of events, or a changed constant.
   - A method throws another exception type, or a new one that no documented base type covers, because a consumer writes its `catch` against the documented ones.
   - A consumer gets a new trim or AOT warning, also through `RequiresUnreferencedCode`, `RequiresDynamicCode` or the update of a dependency, because [its build can stop](https://learn.microsoft.com/en-us/dotnet/core/deploying/trimming/prepare-libraries-for-trimming).

   The fix of a documented defect is not breaking, and the changelog lists it.
   In doubt the [change rules](https://learn.microsoft.com/en-us/dotnet/core/compatibility/library-change-rules) decide.
   Package validation compares the types and their members, and the review looks for the rest.
3. **A new member of a public interface counts as a breaking change only when consumers implement the interface in production.**
   Only their code stops compiling when a member is added.
   A page of the project says which interfaces those are.
4. **A released method gets an overload and never a new parameter,** because a compiled caller looks for the old signature, also when the new parameter is optional.
5. **A member that gets a replacement is marked `[Obsolete]` for at least one release before it is removed,** with the replacement in the message, so a consumer has a version in which both forms work.
   A member that can only fail because the service behind it is gone is removed without that step.
6. **A change of the public API is a [call-out of the pull request](040-commits-and-prs.md#pull-requests),** so the reviewer sees it before a consumer does.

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

## The package

1. **The pack compares the public API with the last release** (`EnablePackageValidation`, `PackageValidationBaselineVersion`), because it finds a break before a consumer does.
2. **The package carries a licence expression and a readme,** because a consumer decides by them on nuget.org.
   An icon is optional.
3. **Its ID has a prefix that is [reserved on nuget.org](https://learn.microsoft.com/en-us/nuget/nuget-org/id-prefix-reservation),** so nobody else can publish a package whose name looks like one of ours.
4. **A dependency has a lowest version and never an exact or a highest one,** because the restore of a consumer fails when another package needs a newer one.
5. **`CentralPackageTransitivePinningEnabled` stays off,** because the pack writes [each pinned package](https://learn.microsoft.com/en-us/nuget/consume-packages/central-package-management) into the package as a dependency that nobody chose.
   An indirect package that needs another version gets a direct reference with a comment.
6. **A released version with a serious fault is [marked as deprecated](https://learn.microsoft.com/en-us/nuget/nuget-org/deprecate-packages) on nuget.org,** with the reason and the version that replaces it, because hiding a version tells nothing to those who have it.

## Symbols

1. **The package has symbols that lead a debugger to the source,** in a `.snupkg` with [Source Link](https://learn.microsoft.com/dotnet/standard/library-guidance/sourcelink), because a consumer steps into the library to understand a failure.
2. **The local check proves the links after the pack,** with the [NuGet package validation tool of Meziantou](https://www.nuget.org/packages/Meziantou.Framework.NuGetPackageValidation.Tool).
   A `PathMap` that renames the source files breaks every link, and neither the build nor the pack reports it.
   <!-- conventions-check: allow link-first-mention - The file can be missing -->
   `.config/dotnet-tools.json` pins the tool, and it finds the `.snupkg` beside the `.nupkg`:

   ```bash
   dotnet tool run meziantou.validate-nuget-package artifacts/package/release/<package>.nupkg --rules Symbols --excluded-rule-ids 119
   ```

   A missing `.snupkg` fails it too.
   Rule 119 is off because it downloads each source file from the server, which fails before the commit is pushed.
   So the tool does not notice a link to another commit or to a file that does not exist.

## Tests, tools and samples

1. **They follow the area folders and the namespaces of this page,** so a reader finds the same area in every project of the repository.
2. **They need no documentation comments and no prefix in their names,** because nobody installs them.
   The project turns CS1591 off for those of their folders that hold public types, below the shared block of the `.editorconfig`, because the compiler otherwise asks for a comment on every public member.
   A comment that they do have follows the general rules.
