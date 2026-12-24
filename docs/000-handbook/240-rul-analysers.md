---
title: The RUL analysers for C#
type: reference
summary: What each of the analysers RUL0001 to RUL0009 in src/CodeRules.Analyzers reports and skips, how a project gets them, and how one is switched off.
audience: [agent, human]
covers: [src/CodeRules.Analyzers/**, Shared.Build.targets]
last_reviewed: 2026-12-24
status: current
---

# The RUL analysers for C#

The analysers in [src/CodeRules.Analyzers/](../../src/CodeRules.Analyzers/) check rules of the [C# coding rules](110-csharp-coding.md) that no package checks.
This page says what each one reports and skips, and the coding rules give the reasons.

## How a project gets them

- [Shared.Build.targets](../../Shared.Build.targets) adds them to every project that imports it, test projects included.
- A project that must build without them sets the property `UseCodeRules` to `false`.
- They have the category `Style` and the severity warning, and the [.editorconfig](../../.editorconfig) makes RUL0007 an error.
- They skip generated code, that is the output of source generators and of the SDK and every file that the `.editorconfig` marks as generated.
- They run in the compiler of every SDK from 10.0.400 on.
- The solution lists the project and its tests, `tests/CodeRules.Analyzers.Tests`, so the checks run both.
- The two projects take only `Shared.Build.props` from the root folder.
  Their packages and versions stand in their own project files, and a central list of versions does not apply to them.

## Braces, patterns and collections

| Rule | Reports | Skips |
|---|---|---|
| RUL0001 | A body without braces of a `for`, `foreach`, `while`, `do`, `using`, `lock` or `fixed`, every such branch of an `if` with an `else`, and a body over several lines of an `if` without one | A `using` or a `fixed` directly followed by another of its kind, whose braces belong to the last one |
| RUL0007 | The braces around the single-line body of an `if` without `else` when the condition fits on one line | A body that is a declaration or a labelled statement or that is or holds an `if`, and a block with a comment or a directive in it or next to its braces |
| RUL0002 | A comparison with constants that a [pattern can express](#comparisons-that-rul0002-reports) | An expression tree, which cannot hold a pattern, and a comparison that a pattern would change |
| RUL0003 | A public, protected or internal method, property, indexer, field or record parameter whose type is a [mutable collection](#collections-that-rul0003-reports), also inside `Task<T>` and `ValueTask<T>` | A `private protected` member, a member of a type that is private or `private protected`, test projects, overrides and interface implementations, and the exceptions below |

### Comparisons that RUL0002 reports

- A chain on one variable, field or property: a lower and an upper bound (`x >= 0 && x <= 10`), `x == A || x == B`, `x != A && x != B` and `x < A || x > B`.
- A single relational comparison (`x < 0` becomes `x is < 0`) where the pattern means the same.

A pattern makes its comparisons at once, so the rule joins the comparisons of a chain only when no call and no write stands between them.
In `reader.Kind != A && reader.Read() && reader.Kind != B` a joined pattern would read the old value, and in `x != A && reader.Read() && x != B` it would decide anew whether the call runs.
This has two limits, because the rule cannot see what other code does:

- A chain with a harmless call in between is not reported, although a pattern would mean the same.
- A chain on a property whose getter changes something is reported, although a pattern reads it once instead of twice.

It skips a comparison that a user-defined operator makes, one with `NaN`, one with a constant that the type of the value does not take (a `float` with `0.1`) and one of references, such as an `object` with a text.
A single comparison is skipped as well in these cases:

- The value is nullable.
- The comparison converts the value and the constant has another type (`b < 5` for a `byte`, but not `l < 5` for a `long`).
- No value or every value passes it (`u < 0` or `u >= 0` for a `uint`), because the compiler rejects the first pattern and warns about the second.

### Collections that RUL0003 reports

- An array, except `byte[]`, which is binary data.
- `ICollection<T>`, `IList<T>`, `ISet<T>`, `IDictionary<TKey, TValue>` and the two without a type parameter, `IList` and `IDictionary`.
- A type that implements one of them, such as `List<T>`, `Dictionary<TKey, TValue>`, `ObservableCollection<T>`, `ConcurrentDictionary<TKey, TValue>` or the builder of an immutable collection.
- `Queue<T>` and `Stack<T>`.

The read-only types of `System.Collections.ObjectModel` and the types of `System.Collections.Immutable` and `System.Collections.Frozen` are not mutable.
Two members keep their mutable type:

- A property with a public setter of a type that a JSON context lists and that has no `[JsonConstructor]`, because the serialiser fills that type through its setters.
- An extension method that returns the type that it extends, such as a registration method that returns its `IServiceCollection`, so that calls can follow each other.
  An extension of an array or of a type from `System.Collections` is reported.

## Types

RUL0005 reports a method that is not private, also a `private protected` one, and returns a tuple, also a nullable one and one inside `Task<T>`, `ValueTask<T>` and `IAsyncEnumerable<T>`.
It skips test projects, overrides and interface implementations.

## Expressions and blocks

### RUL0006: The parentheses of a list over several lines

It reports a list of arguments, attribute arguments or parameters that has an item on another line than its `(`, when the `(` shares its line with the name or the first item, or the `)` with the last item.
It skips a list whose items all start on the line of the `(`, the parameter list of a lambda, a bracketed list and an empty list.
It checks neither the column nor what follows the `)`.

### RUL0004: An object with an initialiser inside a call

It reports an object with an initialiser that is passed without a named local, and one that is an element of a collection initialiser or a collection expression.
It skips an expression tree and the places outside a statement: a constructor initialiser (`: base(...)`, `: this(...)`), the base arguments of a primary constructor, and the initialiser of a field or a property.
An object that is assigned, returned or nested in another initialiser is not reported, and neither is one that reaches a call through a conditional expression, `??`, a switch expression, a tuple or an array initialiser.

Three kinds of places are reported although a local before the statement would change what the code does or would not compile.
Split the statement there, so that the local stands where the object is created:

| The object is created | A local before the statement | Reported | Write instead |
|---|---|---|---|
| Only sometimes: behind `?.`, `&&`, `\|\|`, `??`, `?:` or in a switch arm | Creates it always | `list?.Add(new Item { Id = Next() });` | `if (list is not null) { Item item = new() { Id = Next() }; list.Add(item); }` |
| In every round: in the condition of a loop | Creates it once | `while (Take(new Item { Id = Next() })) { }` | `while (true) { Item item = new() { Id = Next() }; if (!Take(item)) break; }` |
| From a value that exists only inside the statement: a pattern variable, a `case` guard, a `catch` filter or a query | Does not compile, because the value does not exist yet | `if (value is int id && Take(new Item { Id = id })) Run();` | `if (value is int id) { Item item = new() { Id = id }; if (Take(item)) Run(); }` |

In a query, a `let` clause holds the object, and for a guard or a filter a method of its own creates it.
When an earlier argument of the same call calls something as well, bind that one to a local first, so that both run in the old order.

### RUL0008: The lines of a conditional expression

It asks for one line when the whole line has at most 120 characters, and for three lines otherwise.

- The line counts with its indentation and with what stands before and after the conditional.
- A nested conditional and the one around it never fit, so each shows its levels.
- Over three lines, the `?` and the `:` are each the first token on their line, and each is checked on its own.
- A conditional that cannot be joined keeps its lines: one with a comment, a directive or a part over several lines.
- An expression-bodied member, a lambda, an argument and a conditional `ref` expression follow the same form.

It checks neither the indentation nor what follows the tokens.

### RUL0009: The blank line after a wrapped conditional

It reports a statement with a conditional expression over three lines that no blank line follows.

- It covers an expression statement, a local declaration, `return`, `throw` and `yield return`, and a conditional in the block of a lambda belongs to the statement inside the lambda.
- The last statement of a block, a switch section or a file with top-level statements needs no blank line.
- An expression-bodied member and the initialiser of a field or a property are no statements, because RCS0010 already asks for a blank line between members over several lines.
- A conditional in the header of a compound statement, such as the condition of an `if`, is not checked.
