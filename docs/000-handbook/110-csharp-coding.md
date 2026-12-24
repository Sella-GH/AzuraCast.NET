---
title: C# coding rules
type: rules
summary: Types and names, one type per file, braces, patterns, collections, wrapped expressions, constants, points in time, argument validation, asynchronous methods, logging and tests.
audience: [agent, human]
covers: [.editorconfig]
last_reviewed: 2026-12-24
status: current
---

# C# coding rules

These rules apply to the C# code of every project of the repository.
The language version and its features are in [C# language features](100-csharp-language.md), and JSON, Native AOT and the analysers in the [C# rules for JSON, Native AOT and analysers](120-csharp-json-aot-and-analysers.md).
Folders and XML documentation differ between a published library and an app, and each kind that the repository holds has a page of its own.
A rule that the build enforces is named with its diagnostic ID, and its severity comes from the analysis level, the build files or the [.editorconfig](../../.editorconfig).

## Types and names

1. **One type per file, and no type nested in another, a private one included.**
   A reader finds a type by the name of its file (MA0048).
   The generic twin of a type sits in `<Name>.T.cs`.
   A partial file that a generator needs is named by the generator.
   A second job goes into a type of its own, never into a partial file, because that keeps one type with all its dependencies.
2. **Write the type explicitly, never `var`** (IDE0008), so it is visible without an editor.
3. **Use the keyword types** (`string`, `int`), never `String` or `Int32` (IDE0049), so there is one spelling.
4. **`PascalCase` for types, members, constants and static fields, `_camelCase` for private and internal fields,** so a reader sees at the place of use what a name is.
5. **Four spaces, CRLF, UTF-8, a final newline and no trailing white space,** as the `.editorconfig` sets, because a mixed file shows up as a change of every line.
6. **Return a named type, never a tuple, from every method that is not private.**
   A tuple carries no documentation, cannot gain a member without breaking its callers, and a JSON serialiser writes it without its elements.
   Overrides, interface implementations and test projects are exempt.

## Braces, patterns and collections

1. **Every body has braces, with one exception: an `if` without `else` whose body is one statement on one line.**
   The exception keeps short guards short.
   So both branches of an `if` with an `else` have braces (RCS1126), and so do `for`, `foreach`, `while`, `do`, `using`, `lock` and `fixed`, also around a single statement.
   A `using` directly followed by another `using` counts as one block with the braces of the last one (RCS1005).
   The build reports a body over several lines without braces (`csharp_prefer_braces = when_multiline`), and the review looks for a loop without them where no analyser does.
2. **Compare with `null` by pattern** (`is null`, `is not null`, RCS1248), because `==` can be overloaded and a pattern cannot.
3. **Prefer a constant or relational pattern to a comparison** (`is 0`, `is < 0`, `is >= 0 and <= 10`), because the pattern names the value once and reads the same everywhere.
   MA0148 and MA0149 report only `==` and `!=` with a constant, so the review looks for the relational form where no analyser does.
   A comparison that an overloaded operator or a nullable value makes, a `NaN` and an expression tree stay as they are, because a pattern means something else there or does not compile.
4. **Create a collection as the [language features](100-csharp-language.md#language-features) say.**
5. **A dictionary or a set of strings names its comparer** (MA0002), because the default hides the choice between ordinal and culture.
6. **Return and expose a collection as a read-only interface** (`IReadOnlyList<T>`, `IReadOnlyDictionary<TKey, TValue>`), because a caller must not change what it was given.
   The concrete type stays where the caller has to change the collection, where a serialiser fills it through a setter, or where an analyser asks for it on a member that is not public (CA1859).

## Expressions and blocks

1. **Put the parentheses of a parameter or argument list over several lines on their own lines,** aligned with the member, so the list reads as a block.
2. **Bind a repeated expression to a local** instead of computing it again, so that the two copies cannot drift.
3. **Bind an object with an initialiser to a named local before you pass it,** never `Add(new Item { Id = 1 })`, because an initialiser inside a call hides the call.
   Where RCS1124 asks to inline such a local, the local stays and the line carries a suppression with its reason and date.
4. **Scope a disposable with a `using` block when it must be released before the code that follows,** and hoist the declarations that it produces.
   The declaration form (`using var` without a block, written with its type) stays where holding the object to the end of the method is correct.
5. **A wrapped binary expression puts the operator at the end of the line** (RCS0027), so all wrapped conditions look alike.
6. **A conditional expression stands on one line when it fits.**
   A wrapped one has three lines: the condition in parentheses, then `?` and `:`, each first on its line and one indent deeper (RCS1051, RCS0028).
   The three parts then read as a block:

   ```csharp
   string label = (isRequired && !hasDefaultValue)
       ? "required, because nothing else in the configuration sets it"
       : "optional";
   ```

   It fits when the whole line, indentation included, has at most 120 characters, because a diff and two editors side by side still show such a line without scrolling.
   A nested conditional never fits.
   One inside an interpolation or a larger expression that would wrap moves into a local first.
7. **A blank line follows a statement that holds a wrapped conditional expression,** unless it is the last one of its block, because the blank line sets the block apart from the next statement.
8. **Join the parts of a path with `Path.Join`, never `Path.Combine`,** because `Path.Combine` drops every part before one that is rooted, so a name from outside can point outside the folder.
   Where a rooted path is meant to win, say so with `Path.GetFullPath(<path>, <base path>)`.

## Constants

1. **A value that more than one type needs is one constant and never a repeated literal,** because one of two literals is forgotten at the next change.
2. **A constant is a `const` in `PascalCase` and as private as possible,** so that nobody depends on a value that was meant for one place.
   Where shared constants live is in the page for the kind of project.

## Points in time

1. **A point in time is a `DateTimeOffset`, never a `DateTime`,** because it carries its offset and means the same moment on every machine.
   Where a framework returns a `DateTime`, convert it in the same expression.
2. **The current time comes from a `TimeProvider`,** never from `DateTime.UtcNow`, `DateTimeOffset.Now` and their siblings, because a test can replace the clock of a `TimeProvider`.

The banned-symbol list reports both where it applies, and the review looks for them elsewhere.

## Argument validation

1. **Validate an argument with the throw helpers of the framework,** such as `ArgumentNullException.ThrowIfNull` and `ArgumentOutOfRangeException.ThrowIfLessThan`.
   A helper is one line, names the parameter itself and throws the same exception as a check written by hand.
2. **Do not write `x ?? throw new ArgumentNullException(nameof(x))`,** because it is a second form for the same check.
3. **A bad argument is an `ArgumentException` or one of its subclasses, and `InvalidOperationException` is only for the state of an object,** so a `catch` for expected failures never swallows a programming error.

## Asynchronous methods

1. **A public asynchronous method takes a `CancellationToken` as its last parameter and passes it on,** because a caller must be able to stop it.
   A test and the entry point of a program have none, and a method whose signature an interface or a base class fixes has one only when that signature does.
2. **`async void` only for an event handler,** because nobody can await it or catch its exception.
3. **Await a task instead of returning it** (MA0214).
   A `using` or a `try` around the call then lasts as long as the task, and the method appears in the stack trace.

## Logging

1. **Log only through `[LoggerMessage]` partial methods,** never `LogInformation` or another direct call (CA1848).
   The generated code does no work when the level is off, and the message and its event ID stay in one place.
2. **The file of the log methods is ordered by level, from quiet to loud, and within a level by the class that logs.**
   A new entry goes into its place and never at the end, and an event ID stays with its method and is never used again.
3. **A placeholder in a message is `PascalCase`,** because log stores use it as the name of the field.
4. **What a message may hold** is in the [security rules](080-security.md#logs-and-messages).

## XML documentation

How much is documented is in the page for libraries or for apps.
These two rules hold in both.

1. **Refer to a symbol with `<see cref="..."/>`** and use `<c>` only for plain inline code, because the compiler checks a `cref`.
2. **Add no `using` directive only to shorten a `cref`.**
   Qualify the name instead, so the directives show what the code uses.

## Tests

1. **The tests of a project are in `tests/<Project>.Tests`,** which has the folders of the project that it tests ([tests](070-code-layout.md#tests)).
2. **Tests use xunit v3 on Microsoft.Testing.Platform,** switched on in `global.json`, so one runner serves the command line, the editor and the checks.
3. **A helper that several test projects need goes into a class library of its own** that is no test project, instead of being copied.
4. **The rules on tuples and read-only collections do not bind test projects,** because nobody else calls them.
