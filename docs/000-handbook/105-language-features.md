---
title: Language features in this repository
type: rules
summary: Where this repository goes further than the C# language rules or departs from them - polyfills, extension methods, the unions of the models, record bases and one mutable struct.
audience: [agent, human]
covers: [src/AzuraCast.NET/Serialization/RequestPropertySet.cs, src/AzuraCast.NET/Http/MediaTypeMap.cs, src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs]
last_reviewed: 2026-12-25
status: current
---

# Language features in this repository

These rules complete the [C# language features](100-csharp-language.md), and each one says where it changes a general rule.

## Two frameworks with one compiler

1. **The SDK of [global.json](../../global.json) compiles both target frameworks,** so every language feature works on net10.0 too as long as the types that it needs exist there.
2. **PolySharp gives net10.0 the two types that the `union` keyword needs,** and System.Text.Json 11 gives it the unions and the generic `GetTypeInfo<T>()` ([unions](../100-architecture/055-serialisation.md#unions)).
   Every other type that it lacks follows the general rule for [target frameworks](130-csharp-libraries.md#target-frameworks).
3. **A copy of our own is an internal type inside `#if !NET11_0_OR_GREATER` in the namespace of its folder,** because net11.0 has the type itself.
   [MediaTypeMap.cs](../../src/AzuraCast.NET/Http/MediaTypeMap.cs) and its test show the form.

## Extension methods

1. **The name of a public extension class of the library ends in `Extensions`,** because [docfx.json](../site/docfx.json) finds the class by that name, and the site shows a class with another name without its methods.
   [The reference of the extension methods](../500-operations/005-ci.md#the-reference-of-the-extension-methods) says why the site needs it.
2. **An extension class of the library has one documented `extension` block for each receiver type,** because the build copies the description of the receiver to each method and fails when it finds none or several.
3. **In an extension block the `<param>` of the receiver stands on the block,** because the block declares the receiver once, and the methods document only their own parameters, as in [AzuraCastHttpClientRegistration.cs](../../src/AzuraCast.NET/Http/AzuraCastHttpClientRegistration.cs).

## Validation of options

**A rule for one option sits in its setter with the `field` keyword, and a rule that compares several options stays in the validator,** because a setter sees only its own value.
[AzuraCastClientOptions.cs](../../src/AzuraCast.NET/AzuraCastClientOptions.cs) and [AzuraCastNowPlayingWatchOptions.cs](../../src/AzuraCast.NET/PublicApi/NowPlaying/AzuraCastNowPlayingWatchOptions.cs) do so.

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
   What a union does at the boundary of an assembly is in the [union measurements](../400-reference/125-union-measurements.md).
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
