---
title: XML documentation of the library
type: rules
summary: The texts copied from the API document, examples, remarks and links to the guides, and the one form with standard texts in which every client method is documented.
audience: [agent, human]
covers: [tests/AzuraCast.NET.Tests/Contract/DocumentationContractTests.cs, tools/AzuraCast.NET.ModelGenerator/PropertyBuilder.cs, src/AzuraCast.NET/AzuraCastClientOptions.cs, src/AzuraCast.NET/Stations/Podcasts/IAzuraCastStationPodcastsApi.cs, Shared.Build.props]
last_reviewed: 2026-12-25
status: current
---

# XML documentation of the library

These rules complete the [XML documentation](130-csharp-libraries.md#xml-documentation) of a published library.
They bind the library in [src/AzuraCast.NET/](../../src/AzuraCast.NET/) alone, because the other projects publish no documentation.
The library writes its documentation file (`GenerateDocumentationFile` in [Shared.Build.props](../../Shared.Build.props)), and the DocFX site publishes it.

## Texts from the API

1. **A name that mirrors the AzuraCast API follows the [rule for identifiers](050-writing-style.md#language),** a type named after an API object included, so a reader can match the code to the API document.
2. **A text copied from the AzuraCast OpenAPI document into generated documentation keeps its spelling,** and only a typo in it is patched, because a changed text would differ again after the next update.
3. **A property whose API document gives a sample value carries an `<example>` with that value,** for example `<example>500</example>`, because the site shows it next to the property.
   The generator replaces the real host name of a URL or an e-mail address in it with `example.com` ([what stays](../200-development/135-model-generator.md#how-a-model-is-written)), and it drops the examples of lists and objects on purpose ([PropertyBuilder.cs](../../tools/AzuraCast.NET.ModelGenerator/PropertyBuilder.cs)), so such a property carries none.

## Properties and types

1. **An option states its default in a `<remarks>`,** as [AzuraCastClientOptions.cs](../../src/AzuraCast.NET/AzuraCastClientOptions.cs) does (`Defaults to 30 seconds.`), because a caller needs it.
2. **A property that the server assigns carries no remark that says so.**
   A response record is immutable as a type, and its request record leaves out the fields of the server, so the remark adds nothing.
3. **A key public type links the guide that explains it with a `<seealso href>`,** such as `<seealso href="https://azuracast-dotnet.github.sellara.dev/guides/handle-errors.html">Errors</seealso>` on `AzuraCastException`.
   A reader who reaches the type from a search or the editor finds the task there.
   The text is the title of the guide, and the link is its address on the [site](095-community-files-of-the-project.md#links).
   Only the types that a guide is about get one: the client, the account area, the registration, the options, the connections, the root exception, the live feed, the webhook payload and the JSON options.

## The form of a client method

**Every public client method is documented in one form,** the form of [IAzuraCastStationPodcastsApi.cs](../../src/AzuraCast.NET/Stations/Podcasts/IAzuraCastStationPodcastsApi.cs), so a consumer finds the same facts in the same place on every method:

```csharp
/// <summary>
/// Gets one podcast.
/// </summary>
/// <param name="podcastId">The ID of the podcast.</param>
/// <param name="cancellationToken">A token to cancel the call.</param>
/// <returns>The podcast.</returns>
/// <exception cref="System.ArgumentException"><paramref name="podcastId"/> is <see langword="null"/>, empty or a dot segment.</exception>
/// <exception cref="Errors.AzuraCastException">The server answered with an error, gave no answer, or answered with a body that does not fit the model.</exception>
/// <exception cref="Errors.AzuraCastNotFoundException">The station has no such podcast.</exception>
/// <exception cref="Errors.AzuraCastPermissionDeniedException">The key lacks the permission.</exception>
/// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
/// <remarks>
/// Needs the station permission <c language="text">manage station podcasts</c>.
/// </remarks>
```

A [contract test](../../tests/AzuraCast.NET.Tests/Contract/DocumentationContractTests.cs) reads the documentation file and refuses:

- a summary of more than one sentence
- a summary that does not end with a full stop
- an `<exception>` of more than one sentence
- a client method without a `<param>` for each parameter, without `<returns>` or without a line of the `Needs` remark
- the exceptions or `<returns>` out of order
- a `long` ID of a client method that no `System.ArgumentOutOfRangeException` names in a `<paramref>`

The form of the `cref` and the order of the exceptions bind every public method, a static helper included.
`<returns>` and the `Needs` remark are rules for the calls of the client.

## The standard text of a parameter

Word a parameter by its kind, with the text that this section gives for it, and keep a wording of your own only for a parameter that has no kind here (an action, a filter, a format).
The same thing then reads the same on every method.

- **`cancellationToken`:** `A token to cancel the call.`
- **The station:** `The station, by its ID or its short name.`; for several, `The stations to watch, by their IDs or their short names.`
- **An ID:** `The ID of the <thing>.`, for example `The ID of the podcast.`, because the API types the ID of a podcast and of an episode as a plain string.
  Write `The numeric ID of the <thing>.` and `The unique ID of the <thing>.` only where the same thing has both, as a media file does (`id` is a number, `unique_id` a string), so the caller does not confuse them.
  Write `UUID` only where the API document says the value is one.
  The one exception is a podcast and an episode outside the text of their IDs: the document types these IDs as a plain string, and the recorded fixtures hold UUIDs.
- **The body of an update:** `The properties to change.`
  A second sentence states a constraint that is true and that no summary states, for example `A property that is not set is not sent.`
- **The body of a create:** `The <thing> to create.`, for example `The mount point to create.`
- **A stream:** `The stream that holds the <file kind>, which the call reads from its current position and leaves open.`, for example `The stream that holds the image file, which the call reads from its current position and leaves open.`
- **A file name:** `The name of the <file kind> to send.`, for example `The name of the image file to send.`
- **A media type:** `The media type of the file, or <see langword="null"/> to let the library choose: the type that <c language="text">System.Net.Mime.MediaTypeMap</c> of .NET 11 gives the extension of <paramref name="fileName"/>, otherwise <c language="text">application/octet-stream</c>.`
- **A progress object:** `The object that receives the number of bytes that the server has confirmed, after each chunk of the file and at last when the upload has succeeded, or <see langword="null"/> to report nothing.`
- **The position of a log:** `The <see cref="AzuraCastLogContents.Position"/> of an earlier answer, to read only what the log gained since then, or <see langword="null"/> to read from the start of the log.`
- **The type of an asset:** `The type of the asset: <c language="text">album_art</c>, <c language="text">background</c> or <c language="text">browser_icon</c>.`, for the administrator's `assetType` and the station's `type` alike.

## The exceptions

1. **The order is** `System.ArgumentNullException`, the other argument exceptions, `Errors.AzuraCastException`, the specific `Errors.*` types that apply, and `System.OperationCanceledException` last, so a reader finds each exception in the same place on every method.
2. **Each `<exception>` is one sentence,** and an explanation goes into the `<remarks>`, so the list stays readable in the editor.
3. **The argument exceptions of every checked argument are documented,** because a caller reads them in the editor, and several arguments of one kind share one element with a `<paramref>` each:

   | Argument | Exception | Text |
   |---|---|---|
   | A body or a stream | `System.ArgumentNullException` | `... is <see langword="null"/>.` |
   | A stream that cannot be read | `System.ArgumentException` | `... cannot be read.` |
   | A path value | `System.ArgumentException` | `... is <see langword="null"/>, empty or a dot segment.` |
   | A file name | `System.ArgumentException` | `... is <see langword="null"/>, empty or white space.` |
   | A numeric ID | `System.ArgumentOutOfRangeException` | `... is zero or less.`, because the request builder refuses such an ID for every method |
   | A media type | `System.ArgumentException` | `... is not a valid media type.` |
   | A range with an end and no start | `System.ArgumentException` | `... has an end but no start.` |

4. **A missing resource is worded by its scope,** so the text says who lacks it:

   | Call | Text |
   |---|---|
   | Of a station client | `The station has no such podcast.` |
   | A public call that names the station | `The server has no such station or podcast.` |
   | An administrator call | `The server has no such user.` |
   | A resource of the account | `The account has no such API key.` |

5. **A call that answers with a status uses the standard text,** because a `success` set to false is one of the errors that `Errors.AzuraCastException` names.
   Only a call that can answer 200 with `success` set to false, such as a batch call, and a call that refuses a redirect to another address add an `Errors.AzuraCastApiException` element.
6. **A method that builds an address and sends no request documents `Errors.AzuraCastConnectionException`** (`The connection resolver failed to supply a connection.`) instead of `Errors.AzuraCastException`, because no answer of a server can fail it, and its `<remarks>` say that the address is built without a request.
7. **A call that AzuraCast puts behind the check of a station feature adds `Errors.AzuraCastStationUnsupportedException`,** because the server refuses it while the feature is off, worded by the feature (`The station has streamers disabled.`).
   These are, for example, the calls for streamers, mount points, HLS streams, SFTP users, media, playlists, song requests and on-demand media.
   Remote relays, webhooks and podcasts have none, because AzuraCast always reports them as supported.
8. **A `cref` is relative to `AzuraCast.Api`** (`Errors.AzuraCastException`, `Http.AzuraCastDownload`), so the name is qualified as the [rules for XML documentation](110-csharp-coding.md#xml-documentation) ask.

## The permission

1. **The permission is a `<remarks>` over several lines with the real permission IDs of AzuraCast in `<c language="text">`,** so a caller knows what the key needs:

   | Permission | Text |
   |---|---|
   | One of a station | `Needs the station permission ...` |
   | Two of a station | `Needs the station permissions ... and ...` |
   | A global one | `Needs the permission ...` |
   | Two global ones | `Needs the permissions ... and ...` |
   | Only the key of a user, an account call among them | `Needs the key of a user and no permission beyond that.` |
   | None, for a public call | `Needs no key.` |

2. **Further facts go on lines of their own in the same `<remarks>`,** because a method has only one.

## What the server does

1. **A remark, a comment or a page that says what the server does names no version of AzuraCast,** because the number of the package already names the version that it covers, and a version in the text has to change with every release.
   This holds for the comments of the code and of the scripts and for the pages of the documentation as well.
   A link to the source of AzuraCast points to its branch `stable`, which is the newest stable release.
   A fact that holds only up to a version keeps it, such as `0.24.2 or older`, and so do an example of a version number and the record of a release or of a run.
