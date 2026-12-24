---
title: Coding rules and the AZN analysers
type: rules
summary: What the AZN analysers of this repository report and skip for each C# coding rule, where endpoint paths and query keys come from, and how the log events are kept.
audience: [agent, human]
covers: [src/AzuraCast.NET.Analyzers/**, src/AzuraCast.NET/Logging/AzuraCastLog.cs, src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs, src/AzuraCast.NET/Public/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs, .editorconfig, src/AzuraCast.NET/AzuraCastClientFactory.cs, tools/AzuraCast.NET.ModelGenerator/TypeResolver.cs]
last_reviewed: 2026-12-24
status: current
---

# Coding rules and the AZN analysers

This page completes the [C# coding rules](110-csharp-coding.md) with the rules that this repository enforces with analysers of its own, and with the rules that only its library has.
The analysers are in [src/AzuraCast.NET.Analyzers/](../../src/AzuraCast.NET.Analyzers/), of the category `Style` and with the severity warning unless the [.editorconfig](../../.editorconfig) sets another.
The help link of each rule leads to its section here.

## Types and names

**AZN0005 reports a public or internal method that returns a tuple,** also inside `Task<T>` and `ValueTask<T>` ([types and names](110-csharp-coding.md#types-and-names)).
It skips private, protected and private protected methods, overrides, interface implementations and test projects, so the review checks the protected ones.

## Braces, patterns and collections

1. **AZN0001 reports every body without braces** of a `for`, `foreach`, `while`, `do`, `using`, `lock` or `fixed`, and of every branch of an `if` with an `else`.
   Of an `if` without `else` it reports only a body over several lines.
   It skips a `using` directly followed by another `using`, whose braces belong to the last one.
2. **AZN0007 reports the braces around the single-line body of an `if` without `else`** when the condition fits on one line, and it is an error in the [.editorconfig](../../.editorconfig).
   It skips a statement that is a declaration or a labelled statement or that is or holds an `if`, and a block with a comment or a directive in it or next to its braces.
3. **AZN0002 reports a comparison with constants that a pattern can express:**

   - a chain on one variable, field or property: a lower and an upper bound (`x >= 0 && x <= 10`), `x == A || x == B`, `x != A && x != B` and `x < A || x > B`
   - a single relational comparison (`x < 0` becomes `x is < 0`) where the pattern means the same

   It skips an expression tree, which cannot hold a pattern.
   It also skips a comparison that a user-defined operator makes, one with `NaN`, one with a constant that the type of the value does not take (a `float` with `0.1`) and one of references, such as an `object` with a text.
   A single comparison is skipped as well when the value is nullable, when the comparison converts the value and the constant has another type (`b < 5` for a `byte`, but not `l < 5` for a `long`), and when no value or every value passes it (`u < 0` or `u >= 0` for a `uint`), because the compiler rejects the first pattern and warns about the second.
4. **AZN0003 reports a public or internal method, property or field whose type is a mutable collection,** also inside `Task<T>` and `ValueTask<T>`: an array other than `byte[]`, `List<T>`, `Dictionary<TKey, TValue>`, `HashSet<T>` and the others that [ReadOnlyCollectionAnalyzer.cs](../../src/AzuraCast.NET.Analyzers/ReadOnlyCollectionAnalyzer.cs) lists.
   It skips test projects, overrides and interface implementations.
   It also skips a property with a public setter of a type that a JSON context lists and that has no `[JsonConstructor]`, because the serialiser fills that type through its setters.
   A public client method that returns a list returns `Task<IReadOnlyList<T>>`.

## Expressions and blocks

1. **AZN0006 reports a list of arguments, attribute arguments or parameters whose parentheses do not stand on their own lines.**
   The list has an item on another line than its `(`, and the `(` shares its line with the name or the first item, or the `)` with the last item.
   It skips a list whose items all start on the line of the `(`, the parameter list of a lambda, a bracketed list and an empty list.
   It checks neither the column nor what follows the `)`.
2. **AZN0004 reports an object with an initialiser that is passed without a named local,** and also one that is an element of a collection initialiser or a collection expression.
   It skips an expression tree and the places that hold no local: a constructor initialiser (`: base(...)`, `: this(...)`), the base arguments of a primary constructor, and the initialiser of a field or a property.
   An object that is assigned, returned or nested in another initialiser is not reported, and neither is one that reaches a call through a conditional expression, `??`, a switch expression, a tuple or an array initialiser.
3. **AZN0008 asks for a conditional expression on one line when the whole line has at most 120 characters, and over three lines otherwise** ([general rule](110-csharp-coding.md#expressions-and-blocks)).
   The line counts with its indentation and with what stands before and after the conditional.
   A nested conditional and the one around it never fit, so each shows its levels.
   Over three lines, the `?` and the `:` are each the first token on their line, and each is checked on its own.
   A conditional that cannot be joined keeps its lines: one with a comment, a directive or a part over several lines.
   One in the hole of an interpolation that does not fit moves into a local.
   An expression-bodied member, a lambda and an argument follow the form too, and a conditional `ref` expression is checked the same way.
   It skips the output of source generators and of the SDK and checks neither the indentation nor what follows the tokens.
4. **AZN0009 reports a statement with a conditional expression over three lines that no blank line follows.**
   It covers an expression statement, a local declaration, `return`, `throw` and `yield return`, and a conditional in the block of a lambda belongs to the statement inside the lambda.
   The last statement of a block, a switch section or a file with top-level statements needs no blank line.
   An expression-bodied member and the initialiser of a field or a property are no statements, because RCS0010 already asks for a blank line between members over several lines.
   A conditional in the header of a compound statement, such as the condition of an `if`, is not checked, and the output of source generators and of the SDK is skipped.
5. **An explicit `Dispose()` that builds a disposed object on purpose, as the input of a test, is allowed,** because a block could not make one.
6. **The model generator writes the same wrapped forms,** because its files are analysed like the others.
7. **No analyser of the build reports `Path.Combine`,** but the CodeQL rule `cs/path-combine` does in the part [codeql](../500-operations/085-run-codeql-locally.md), so the review looks for it.

## Constants

1. **Endpoint paths come from the generated request descriptions,** which take them from the OpenAPI document, never from a literal in a client, because one spelling for each segment keeps a typo from becoming a wrong request.
   The one exception is the path of the live feed, `api/live/nowplaying/sse`.
   It belongs to Centrifugo and is not in the OpenAPI document, so it stays a constant of [AzuraCastNowPlayingWatcher.cs](../../src/AzuraCast.NET/Public/NowPlaying/Live/AzuraCastNowPlayingWatcher.cs).
2. **The names of parameters, query keys and form parts are constants of the generated [AzuraCastParameterNames.g.cs](../../src/AzuraCast.NET/Operations/AzuraCastParameterNames.g.cs),** never string literals.
   The request builder checks the name against the description of the operation at run time and escapes the key and its value ([AzuraCastRequestBuilder.cs](../../src/AzuraCast.NET/Http/AzuraCastRequestBuilder.cs)).
   The key `cf_connect` of the live feed is the same exception as its path.

## Points in time

1. **RS0030 reports `System.DateTime` and the static clocks in the library, the samples and the AOT check** ([the banned symbols](125-json-and-build-rules.md#the-banned-symbols)).
   It does not bind the other test projects, the tools and the analysers, so the review checks the [two rules](110-csharp-coding.md#points-in-time) there.
   A source text in a string of a test is no code.
2. **The library reads the `TimeProvider` that the client factory takes from the service container,** or `TimeProvider.System` without one, so an application can replace the clock.
3. **The [model generator](../200-development/135-model-generator.md) maps the format `date-time` to `DateTimeOffset` and stops with an error on a schema that resolves to `DateTime`,** so a new AzuraCast version cannot bring one into the models.

## Argument validation

**A [throw helper](110-csharp-coding.md#argument-validation) is used for a nullable value after a test for a value as well,** for example `ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero)`, so every guard reads alike.

## Log events

1. **The log methods of the library are extension methods of the one internal class [AzuraCastLog.cs](../../src/AzuraCast.NET/Logging/AzuraCastLog.cs),** and each sample has its own, for example [Logging.cs](../../samples/AzuraCast.NET.Samples.Console/Logging.cs), because the events of a sample are not those of the library.
2. **Every event of the library has the category `AzuraCast.Api`, an event ID and an event name.**
   The category is the constant `AzuraCastLog.CategoryName` and never the name of a type, so a consumer filters the library by one category and finds an event by its ID.
   The ranges of the IDs and all events with their messages are in the [log events](../400-reference/105-log-events.md), which own the table.
3. **At `Debug` and above a request appears as its method and its path only,** never with its host, its query or its headers ([log records](085-api-key-and-logs.md#log-records-and-exceptions)).
4. **The text of a `Trace` event is built only after `IsEnabled(LogLevel.Trace)` is true,** with `SkipEnabledCheck = true` on the method, because building it is expensive.
