---
title: Language features in this repository
type: rules
summary: Where this repository goes further than the C# language rules or departs from them - polyfills, public extension methods, the unions of the models, record bases and one mutable struct.
audience: [agent, human]
covers: [src/AzuraCast.NET/Serialization/RequestPropertySet.cs, src/AzuraCast.NET/Http/MediaTypeMap.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/Public/NowPlaying/AzuraCastNowPlayingWatchOptions.cs]
last_reviewed: 2026-12-24
status: current
---

# Language features in this repository

These rules complete the [C# language features](100-csharp-language.md), and each one says where it changes a general rule.

## Two frameworks with one compiler

1. **The SDK of [global.json](../../global.json) compiles both target frameworks,** so every language feature works on net10.0 too as long as the types that it needs exist there.
2. **A type that net10.0 lacks comes from a maintained package where there is one.**
   PolySharp gives the two types that the `union` keyword needs, and System.Text.Json 11 gives net10.0 the unions and the generic `GetTypeInfo<T>()` ([unions](../100-architecture/055-serialisation.md#unions)).
3. **Without a package, the polyfill is an internal copy inside `#if !NET11_0_OR_GREATER` in the namespace of its folder,** under the name and signature of the API, so both frameworks send and return the same.
   Its header names the source, the version and the licence, and a net11.0 test compares it with the framework, as [MediaTypeMap.cs](../../src/AzuraCast.NET/Http/MediaTypeMap.cs) and its test do.
4. **A difference of the runtime that no polyfill removes goes behind `#if NET11_0_OR_GREATER`,** with the net10.0 code in `#else`, as small as the difference allows.

## Extension methods

1. **A public extension method of the library keeps its `this` parameter** until DocFX lists the members of an extension block in the API reference, because the method would otherwise be missing on the site.
   This is an exception to the extension blocks of the [language features](100-csharp-language.md#language-features), and it covers only the library, because no other project has a reference.
2. **In an extension block the `<param>` of the receiver stands on the block,** because the block declares the receiver once, and the methods document only their own parameters, as in [AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs).

## Validation of options

**A rule for one option sits in its setter with the `field` keyword, and a rule that compares several options stays in the validator,** because a setter sees only its own value.
[AzuraCastClientOptions.cs](../../src/AzuraCast.NET/AzuraCastClientOptions.cs) and [AzuraCastNowPlayingWatchOptions.cs](../../src/AzuraCast.NET/Public/NowPlaying/AzuraCastNowPlayingWatchOptions.cs) do so.

## C# 15 features

1. **An assignment in a constructor and a member of an object initialiser count as an initialiser** of a property or field of an interface type, which [keeps `new(comparer)`](100-csharp-language.md#c-15-features), because their target takes no collection expression either.
2. **`InferClosedTypePolymorphism` stays off,** because System.Text.Json would otherwise change the JSON of a type when it is marked `closed`.
3. **The generated models use unions, and the owner has agreed to that.**
   A property that holds several kinds of value is a union on both frameworks ([unions](../100-architecture/055-serialisation.md#unions)), and the model generator writes them ([Generated unions](../400-reference/155-generated-unions.md)).
   They are the public structs of the library, because the compiler makes a struct of a union.
   They depart from the general rule on [unions](100-csharp-language.md#c-15-features) in their cases and their classifier.
   A case is the type that the API document gives, such as `long` or `string`, and no `sealed record class`, because a wrapper would not match the JSON of the server.
   No classifier is named, because the kind of the first JSON token picks the case, and a value of a kind that no case takes fails to be read.
   Code switches over the cases without a discard arm, so that a new case is reported where it is missing.
   Any other union needs the agreement of the owner ([C# 15 features](100-csharp-language.md#c-15-features), [measurements](../400-reference/125-union-measurements.md)).
4. **A union is kept only while the publish with Native AOT shows no new warning and both target frameworks build,** because its types come from a polyfill on net10.0 ([the AOT check](../500-operations/005-ci.md#the-aot-check)).
5. **A union that CA1508 reports as "always true" gets a narrow suppression that names [dotnet/sdk#57085](https://github.com/dotnet/sdk/issues/57085),** and IDE0079 reports it once the analyser understands unions.

## Records and structs

1. **A generated model and a generated request is a `sealed record class` with `init` properties in its body,** for example [AzuraCastAccountMeRole.g.cs](../../src/AzuraCast.NET/Account/AzuraCastAccountMeRole.g.cs).
   A property is `required` only where the schema requires the value, because the API document lets the other values be absent.
2. **The base of a request is an `abstract record class`,** because it is never sent itself.
   **The base of a response stays a `record class`,** so that a case that the document does not list is read as the base.
   The cases of a hierarchy, such as those of the webhook, are each a `sealed record class`.
3. **[RequestPropertySet.cs](../../src/AzuraCast.NET/Serialization/RequestPropertySet.cs) is the one mutable struct.**
   It is the set of bits of a request record and changes after its creation, so it cannot be `readonly`, and it implements `IEquatable<T>` by hand.
4. **A default other than `default(T)` of a struct in body form moves into an explicit constructor or to the callers,** because a property initialiser on a struct needs such a constructor (CS8983).
   The properties of the struct are `required` `init` properties in the body, so it exposes no `Deconstruct`.
5. **`ref readonly` goes only where the method keeps the reference or returns it by reference,** and `in` in every other place where the [general rule](100-csharp-language.md#records-and-structs) allows it.
   The operators that the compiler generates for a record struct take their operands by value.
