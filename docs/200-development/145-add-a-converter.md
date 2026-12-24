---
title: Add a converter to the model generator
type: guide
summary: Know the converters for the PHP quirks of AzuraCast and the properties that the generator gives them, and add one with its generator rule when a fixture shows a new quirk.
audience: [agent, human]
covers: [src/AzuraCast.NET/Serialization/AzuraCast*Converter.cs, tools/AzuraCast.NET.ModelGenerator/TypeResolver.cs, tools/AzuraCast.NET.ModelGenerator/PropertyBuilder.cs, tools/AzuraCast.NET.ModelGenerator/FileLayout.cs, tools/AzuraCast.NET.ModelGenerator/GeneratorRules.cs, src/AzuraCast.NET/Serialization/AzuraCastJsonContext.cs, tests/AzuraCast.NET.ModelGenerator.Tests/ConverterRuleTests.cs]
last_reviewed: 2026-12-24
status: current
---

# Add a converter to the model generator

Use this guide to find which property gets which converter and to add a converter for a new quirk.
A property needs a converter when the server writes a value that the options of [AzuraCastJsonContext.cs](../../src/AzuraCast.NET/Serialization/AzuraCastJsonContext.cs) cannot read.
The options read names as snake case, enums as text and a nullable annotation as a rule; they know nothing of the habits of PHP, so the library has hand-written converters in [src/AzuraCast.NET/Serialization/](../../src/AzuraCast.NET/Serialization/).

## Before you start

- Read [Run the model generator and add a patch](135-model-generator.md), which this guide continues.
- Find the quirk in a fixture or in the AzuraCast source, because a converter is added only for a quirk that one of them shows.
  A wrong schema is a [patch](135-model-generator.md#fix-a-document-defect-with-a-patch), and a whole class of properties is a [rule](135-model-generator.md#add-a-rule-to-the-generator).

## The converters

| Converter | The quirk | What the generator matches |
|---|---|---|
| [AzuraCastUnixSecondsConverter](../../src/AzuraCast.NET/Serialization/AzuraCastUnixSecondsConverter.cs) | A time is an integer of Unix seconds, not a date-time text. | An integer property that is not a list item and whose name or description is one of the `UnixSecond*` tables of [GeneratorRules.cs](../../tools/AzuraCast.NET.ModelGenerator/GeneratorRules.cs); the property becomes a `DateTimeOffset` ([TypeResolver.cs](../../tools/AzuraCast.NET.ModelGenerator/TypeResolver.cs)). |
| [AzuraCastPhpEmptyArrayDictionaryConverter&lt;TValue&gt;](../../src/AzuraCast.NET/Serialization/AzuraCastPhpEmptyArrayDictionaryConverter.cs) | PHP writes `[]` for an empty map. | A property whose own type is a dictionary, not a list item or a nested dictionary: the converter reads `[]` as an empty dictionary. |
| [AzuraCastPhpEmptyArrayObjectConverter&lt;T&gt;](../../src/AzuraCast.NET/Serialization/AzuraCastPhpEmptyArrayObjectConverter.cs) | PHP writes `[]` for an empty object. | A record property named in `PhpEmptyArrayObjectProperties` of the rules (`changes` and `config`); the property is nullable, and the converter reads `[]` as `null` ([PropertyBuilder.cs](../../tools/AzuraCast.NET.ModelGenerator/PropertyBuilder.cs)). |
| [AzuraCastLenientEnumConverter&lt;TEnum&gt;](../../src/AzuraCast.NET/Serialization/AzuraCastLenientEnumConverter.cs) | The server stores a setting as a client sent it and treats an unknown value like an empty one. | An enum property of an answer named in `LenientEnumProperties` of the rules (`crossfade_type`); the converter reads a text that the enum does not have as the default of the enum. |
| [AzuraCastLenientEnumListConverter&lt;TEnum&gt;](../../src/AzuraCast.NET/Serialization/AzuraCastLenientEnumListConverter.cs) | The server stores a list as a client sent it, and PHP's `explode` gives `[""]` for an empty text. | A list-of-enum property named in `LenientEnumListProperties` of the rules (`backend_options` and `triggers`); the converter skips every text that the enum does not have. |
| [AzuraCastLenientStringConverter](../../src/AzuraCast.NET/Serialization/AzuraCastLenientStringConverter.cs), [AzuraCastLenientBooleanConverter](../../src/AzuraCast.NET/Serialization/AzuraCastLenientBooleanConverter.cs) | The server stores a webhook configuration as a client sent it, so a text or a switch can come back as a number, and a switch as a text. | A string or Boolean property of an answer whose schema starts with `StoredAsSentSchemaPrefix` of the rules (`StationWebhookConfig_`). |
| [AzuraCastLenientStringListConverter](../../src/AzuraCast.NET/Serialization/AzuraCastLenientStringListConverter.cs), and `AzuraCastLenientStringConverter` for a single text | PHP turns an array key of digits into a number, so a text that the server takes from a key can come as one. | A property of an answer named in `PhpArrayKeyProperties` of the rules (the labels of a chart and the custom field of a bulk preview). |

## Steps

### Write the converter

Write it in `Serialization/` as a `public sealed class` with the `AzuraCast` prefix ([why](../000-handbook/125-json-and-build-rules.md#json-and-serialisation)), derived from `JsonConverter<T>`, with a test in [tests/AzuraCast.NET.Tests/Serialization/](../../tests/AzuraCast.NET.Tests/Serialization/).
It stays compatible with Native AOT and trimming as [the converters](../100-architecture/055-serialisation.md#the-converters) describe.

### Teach the generator to attach it

Add a name table to the rules and a branch to the property builder or the type resolver, with a test like [ConverterRuleTests.cs](../../tests/AzuraCast.NET.ModelGenerator.Tests/ConverterRuleTests.cs).

### Add its name to the file layout

Add the name of the converter to the list in `FileLayout`, which decides whether a generated file gets `using AzuraCast.Api.Serialization;` ([FileLayout.cs](../../tools/AzuraCast.NET.ModelGenerator/FileLayout.cs)).

### Run the generator

```bash
dotnet run --project tools/AzuraCast.NET.ModelGenerator -c Release
```

### Update the documents

Add the row to [the converters](#the-converters), and add the converter to [Serialisation](../100-architecture/055-serialisation.md#the-converters), the [code map](../400-reference/005-code-map.md) and [JSON and build rules](../000-handbook/125-json-and-build-rules.md#json-and-serialisation), which name the converters or count them.

## Check the result

```bash
dotnet test --solution AzuraCast.NET.slnx -c Release
```

The tests of the converter and of the generator rule pass, and a second run of the generator reports `0 written, 0 deleted`.

## Related

- [Run the model generator and add a patch](135-model-generator.md)
- [Serialisation](../100-architecture/055-serialisation.md) explains the contexts, the options and the request records that these converters work inside.
- [Serialise the models yourself](../300-guides/publish-with-native-aot.md#serialise-the-models-yourself), where an application uses the converters through a context of its own.
