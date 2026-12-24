---
title: Union measurements
type: reference
summary: What a C# union does when it leaves its assembly, measured with SDK 11.0.100 in spikes and checked on the generated models, covering the emitted code, Native AOT, JSON, compatibility and net10.0.
audience: [agent, human]
covers: [src/AzuraCast.NET/Serialization/**, src/AzuraCast.NET/Admin/AzuraCastInt64OrString.g.cs, src/AzuraCast.NET/Stations/Media/AzuraCastDoubleOrDoubleList.g.cs, src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaPlaylistOrInt64.g.cs, src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaPlaylistRequestOrInt64.g.cs]
last_reviewed: 2026-12-24
status: current
---

# Union measurements

This page lists what a C# union does at the boundary of an assembly, the measurements behind the rule on unions in [C# language features](../000-handbook/100-csharp-language.md#c-15-features) and behind [the unions of the models](../000-handbook/105-language-features.md#c-15-features).
The rows without a date in their subject were measured on 2026-11-15 with SDK `11.0.100` and System.Text.Json `11.0.0` in spikes outside this repository; the spikes were not repeated in it.
The generated models of this repository were checked separately on 2026-12-13 with SDK `11.0.101` ([generated unions](155-generated-unions.md)), and net10.0 on 2026-12-21.

| Subject | What was measured |
|---|---|
| What the compiler emits | A `union U(A, B)` is a struct with `[Union]`, the interface `System.Runtime.CompilerServices.IUnion`, a property `object? Value` and one public constructor per case; the conversion from a case calls its constructor, and `readonly union` gives a `readonly struct`. |
| Native AOT and trimming | A union registered in a source-generated JSON context published with Native AOT without a new warning, and a fully trimmed Native AOT consumer read and wrote both cases correctly. |
| JSON, writing and reading | System.Text.Json writes the active case alone, without a wrapper or a discriminator, and its source generator supports unions. Reading picks the case by the first token (string, number, object). |
| JSON, two object cases | The union needs `[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]`, which picks the case by its property names; without it the generator warns with SYSLIB1227 and every read throws. The classifier refuses a union, at its first use and for writing too, when the property names of one case are a subset of another's, unless the larger case marks its properties `required`; a case without data next to an object case is refused the same way. |
| Compatibility | JSON with none of the known property names throws `JsonException`, and JSON of an unknown case that shares a known case's names is read as that case without an error. A consumer compiled against fewer cases throws `SwitchExpressionException` from a switch without a discard arm when a new case arrives, and `MissingMethodException` when it constructs a case that was removed; recompiling reports the missing arm as warning CS8509. Reordering the cases changes nothing. |
| The generated models, 2026-12-13 | A union of an object and a number, and one of a number and a list of numbers, reads and writes by the kind of the token with source generation and with Native AOT. A `null` item of a list of unions reads as a union without a case. The type information of a union case is built without the contract modifier of the JSON context, so a request record that is a case is written whole. |
| net10.0, 2026-12-21 | With SDK `11.0.101`, PolySharp `1.17.1` (only `UnionAttribute` and `IUnion`, internal) and System.Text.Json `11.0.1`, a `public readonly union U(long, string);` compiles on net10.0, and the source generator of System.Text.Json 11 reads and writes it by the kind of the token; System.Text.Json 10 throws on a union. A Native AOT publish of a net10.0 consumer gave no warning. A consumer with a C# 14 compiler uses the constructors and `Value` but gets CS9327 for the implicit conversion of a case. |
| Analysers | A public union also gets CA1815 ("should override Equals and the equality operators"), because it is a public struct. |
