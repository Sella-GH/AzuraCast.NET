---
title: Generated unions
type: reference
summary: Which properties the model generator writes as a C# union, which compositions stay a JsonElement, how a union is named and which compositions the snapshot holds.
audience: [agent, human]
covers: [tools/AzuraCast.NET.ModelGenerator/TypeResolver.cs, tools/AzuraCast.NET.ModelGenerator/UnionBuilder.cs, tools/AzuraCast.NET.ModelGenerator/UnionEmitter.cs, src/AzuraCast.NET/Admin/AzuraCastInt64OrString.g.cs, src/AzuraCast.NET/Stations/Media/AzuraCastDoubleOrDoubleList.g.cs, src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaPlaylistOrInt64.g.cs, src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaPlaylistRequestOrInt64.g.cs, openapi/openapi.yml, openapi/patches.yml]
last_reviewed: 2026-12-24
status: current
---

# Generated unions

This page says how the [model generator](../200-development/135-model-generator.md) writes a property that holds several kinds of value.

## Properties of several kinds of value

A property whose schema is a `oneOf` or `anyOf` of more than one member that is not null (an integer or a text, a number or a list of numbers) is a C# 15 `union` on both frameworks.
The runtime types behind the syntax (`UnionAttribute`, `IUnion`) exist only in .NET 11, so the net10.0 build of the library polyfills them with PolySharp and reads and writes them with System.Text.Json 11 ([Unions](../100-architecture/055-serialisation.md#unions)).
A member that is `null` only makes the property nullable, and a composition with one member left is that member's type, so neither is a union.
The reader of the document turns a `oneOf` of members that hold nothing but a `type` into one schema with several types, and the generator reads that schema as the same composition.

System.Text.Json reads a union by the kind of the first JSON token (a Boolean, a number, a string, an array or an object) and writes the active case alone.
The generator therefore builds a union only when every case is one that the serialiser supports and no two cases share a kind; otherwise the property stays a `JsonElement`, and the report lists it under "Compositions read as JsonElement" with the reason:

| Case of a composition | Kind of token | Union |
|---|---|---|
| `boolean` | Boolean | Yes |
| `integer`, `number` or an integer enum | Number | Yes, one case of this kind |
| `string`, a string enum or a date-time | String | Yes, one case of this kind |
| `array` | Array | Yes, one case of this kind |
| An object with properties, or a dictionary | Object | Yes, one case of this kind |
| A second case of a kind that is taken (`integer` and `number`, two objects, an object and a dictionary) | The same | No: System.Text.Json cannot tell the cases apart, and two object cases would need a structural classifier, which no schema of the document needs |
| A polymorphic record, a `oneOf` inside a `oneOf`, a case that allows `null` or a case without a type | | No: a union does not support them |
| A composition at the root of a body or the value of a dictionary | | No: a union is not written there |

The types follow the other rules of the generator:

- A union is named after its cases with `Or` between them, a list ends in `List` and a dictionary in `Map` ([`AzuraCastDoubleOrDoubleList`](../../src/AzuraCast.NET/Stations/Media/AzuraCastDoubleOrDoubleList.g.cs), [`AzuraCastStationMediaPlaylistOrInt64`](../../src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaPlaylistOrInt64.g.cs)).
  The word of an item that can be null starts with `Nullable`.
  Properties whose case types are the same share one union, whatever the order of the cases.
  A request record is the case of a request property, so a request has a union of its own ([`AzuraCastStationMediaPlaylistRequestOrInt64`](../../src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaPlaylistRequestOrInt64.g.cs)).
- A union is a `public readonly union` in its own `*.g.cs` file, in the folder and namespace that the usage of its types gives it, like every other generated type.
  Its documentation names each case, the token it is read from, the description of the member in the document and whether AzuraCast sends it, accepts it or both.
  That comes from the marks `readOnly` and `writeOnly` of the member, and without a mark from the use of the union in responses and requests.
  The compiler writes the struct, so CA1815 is suppressed on it with the reason.
- A property of a union is declared like any other property, with the union as its type, and a `required` property of a union is `required` on both frameworks.
- The context registers every union with a `[JsonSerializable]` attribute, without a condition.
- `JsonSerializerOptions` that the context sets (`RespectNullableAnnotations`, `UseStringEnumConverter`, `AllowOutOfOrderMetadataProperties`) and the options of the request records read and write unions without change.
  One limit stays: `JsonSerializer.Serialize` writes a request record that is a case of a union whole, without the contract modifier that makes a request record write only the properties that were set.
  The body that a call sends is written asynchronously and holds only the set properties ([StationMediaApiTests.cs](../../tests/AzuraCast.NET.Tests/Stations/Media/StationMediaApiTests.cs)).
  The only such record today, [`AzuraCastStationMediaPlaylistRequest`](../../src/AzuraCast.NET/Stations/Media/AzuraCastStationMediaPlaylistRequest.g.cs), has two properties, the identifier and the weight, and AzuraCast reads a weight of `null` like a missing one.
  The union property of the request that holds it keeps its own tracking.

The compositions of the snapshot with the patches applied, counted on 2026-12-16:

| Where | Cases | Result |
|---|---|---|
| `Api_StationMedia.playlists`, items | `Api_StationMediaPlaylist` (an object), an integer (`writeOnly`) | `AzuraCastStationMediaPlaylistOrInt64`, and in the request `AzuraCastStationMediaPlaylistRequestOrInt64` |
| `Api_Station_Waveform.data`, items | a number, an array of numbers | `AzuraCastDoubleOrDoubleList`, for the response and the request |
| `Api_Admin_NewApiKey.user`, `Api_Admin_NewLoginToken.user` | an integer or a text | [`AzuraCastInt64OrString`](../../src/AzuraCast.NET/Admin/AzuraCastInt64OrString.g.cs), in the request only: the server accepts both cases |
| A `oneOf` of one member and a nullable empty object (23 places, 20 of them outside the skipped schemas of the web interface) | One member and `null` | That member, nullable; not a union |
| `Api_Form_NestedOptions` items | Two references, both objects | Not a model: only `Api_Stations_Vue_PodcastsProps` uses it, a schema of the web interface that the generator skips |
| The `anyOf` of an integer and a text of a path parameter (3 places: `media_id` of `postMediaArt` and `deleteMediaArt`, and the shared `StationIdRequired`) | | Not a model: the operation descriptions type the parameters |

The other `JsonElement` properties of the models (the quota of a storage location, the options of a form, a webhook configuration) have no `oneOf` or `anyOf` in the document, only a schema without a type, and stay `JsonElement`.
