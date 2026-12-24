---
title: C# rules for JSON, Native AOT and analysers
type: rules
summary: Source-generated JSON, Native AOT and trimming, invariant formatting, the analysers, nullable, suppressions with reason and date, zero warnings, banned symbols and Runtime Async.
audience: [agent, human]
covers: [.editorconfig]
last_reviewed: 2026-12-24
status: current
---

# C# rules for JSON, Native AOT and analysers

These rules apply to the C# code of every project of the repository and continue the [C# coding rules](110-csharp-coding.md).
A rule that the build enforces is named with its diagnostic ID, and its severity comes from the analysis level, the build files or the [.editorconfig](../../.editorconfig).

## JSON and serialisation

1. **JSON is source-generated.**
   Every serialised type is registered in a `JsonSerializerContext` of the project, because reflection-based JSON fails in a trimmed or AOT-compiled application.
   Every executable turns it off (`JsonSerializerIsReflectionEnabledByDefault` is `False`), so a type that nobody registered fails at its first use in a test and not only in the published application.
   The one exception is a package that has no support for source generation, for its own types only.
2. **Every call passes a `JsonTypeInfo<T>` property of the context,** never `GetTypeInfo(typeof(T))`, so a missing registration fails the build and not the call.
   An open generic type cannot have such a property, so `GetTypeInfo<T>()` of the options is the way there.
3. **Look for a converter of the framework before writing one,** and put a converter of our own on the property that needs it, where the generator and the trimmer see it.

## Native AOT and trimming

The rules on reflection, LINQ, trim warnings and publishing bind every project that is published with Native AOT or is used by one.
The others bind every project.

1. **Add no reflection,** because it hides members from the trimmer and fails in the published application.
   Use patterns, generics, `nameof` or a switch expression instead.
2. **Use no LINQ,** but loops and collections with a known size, because its generic code grows the binary and allocates on each call.
   Tests may use it.
3. **Trimming and AOT warnings are errors** (IL2xxx, IL3xxx), so the plain build fails and not only the publish.
4. **A new package, a new package version and a change of the serialisation come with a publish that shows no new warning,** because some warnings appear only there.
   Before you plan around a new API, read in the XML documentation of the package (`~/.nuget/packages/<id>/<version>/lib/<tfm>/*.xml`) what it does, and check that it is marked safe for trimming and AOT.
5. **A regular expression is a `[GeneratedRegex]` partial member with a timeout** (MA0110, MA0009).
   Only a pattern that is built at run time cannot be generated, and it has a timeout too.
   The generated code needs no start-up work, and a pattern without a timeout can hang on hostile input.
   MA0009 reports only a pattern that it cannot prove to run in linear time (since Meziantou.Analyzer 3.0.361), so the review looks for the timeout of the others.
6. **Format invariant data with the invariant culture:** `string.Create(CultureInfo.InvariantCulture, $"...")` when the text holds a number, a date or a time.
   Invariant data is what a program reads again, such as a stored value, an address, a hash or a file name, and its text otherwise changes with the culture of the machine.
   A text that a user reads follows the culture of the user.
   A text of only strings, characters, enum values or `Guid`s stays a plain interpolation (MA0185).
   Never set `CultureInfo.CurrentCulture` for it, because that changes every other text too.

## Analysers and warnings

1. **The analysers run in every build,** with `AnalysisLevel` `latest-all` and `EnforceCodeStyleInBuild`: the analysers of the .NET SDK, Roslynator, Meziantou, Sonar and the banned-symbol analyser.
   A rule that only the editor reports is seen by one person.
2. **A build ends with 0 warnings, in every configuration,** because a new warning is invisible among old ones.
   The checks build with warnings as errors, and a build of your own only shows them, so unfinished work still compiles.
3. **A finding is fixed.**
   It is suppressed only when the code is right and the rule is wrong there, as narrowly as possible, and [the suppression carries its reason and its date](050-writing-style.md#comments):

   ```csharp
   [SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "The service expects lower case (2026-12-23).")]
   ```

   Never leave `<Pending>`, which is no reason.
4. **A suppression of something that appears only in some configurations sits inside the same `#if`,** because the other configurations report it as unnecessary (IDE0079).
5. **A rule is turned off for the whole repository only when it contradicts a convention of this handbook or the shape of an outside API that the project follows, or reports nothing worth fixing here,** in the `.editorconfig` and with the reason in a comment, never to silence one place.
   Where two packages report the same thing, one of the two rules is off and the comment names the one that stays.
6. **Nullable annotations are correct, and nullable warnings are errors,** because a wrong annotation is a bug that somebody meets as a `NullReferenceException`.
   Do not silence one with `!` where a check or another type states the truth.
7. **The banned-symbol list holds what the code must not use,** one symbol for each line with the reason after it (RS0030), so the reader of the finding learns what to use instead.
8. **The audit of the packages covers all of them, the indirect ones included** (`NuGetAuditMode` `all`), and its warnings are errors ([dependencies](080-security.md#dependencies)).
9. **Code that a generator of our own writes is analysed like code written by hand.**
   The generator writes what a person would write, and no rule is lowered for its files.
   The shared block of the `.editorconfig` treats every `*.g.cs` file as generated code, so a project whose own generator writes such files sets `generated_code = false` for their folders below the block.
   The output of the framework and of packages is exempt, because nobody here can change it.

## Runtime Async

**Runtime Async is on wherever the target framework allows it** (`runtime-async=on` in `Features`, from .NET 11 on).
An `async` method that returns a `Task` or a `ValueTask` then has no state machine and appears under its own name in a stack trace.
A project with several target frameworks sets the switch only for those that can run it.
