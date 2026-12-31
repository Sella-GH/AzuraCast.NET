# Changelog

All notable changes to this project are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
The version of the package is the version of the AzuraCast release that it covers, with an optional fourth number for a fix of the library alone ([the version scheme](docs/500-operations/025-releases.md#the-version-scheme)).

## [Unreleased]

## [0.24.5] - 2026-12-31

This version covers AzuraCast 0.24.5.

### Changed

- The package follows AzuraCast 0.24.5, whose API is the one of 0.24.4 ([changelog of AzuraCast](https://github.com/AzuraCast/AzuraCast/blob/0.24.5/CHANGELOG.md)).
  Nothing changes in your code.

## [0.24.4] - 2026-12-30

This version covers AzuraCast 0.24.4.

### Breaking

- **A backup needs a storage location.**
  `AzuraCastAdminBackupRunCreateRequest.StorageLocation` is now a required `long` instead of a `long?`, because AzuraCast 0.24.4 refuses a backup over the API without one.
  Set it to the ID of a storage location of the type backup, which `client.Admin.StorageLocations.ListAsync` lists.
- **The numbers behind `AzuraCastStationPermission.Automation`, `WebHooks` and `Podcasts` are one higher,** because the new `Sftp` stands before them, in the order of AzuraCast.
  Build compiled code that uses these members again, and store a permission by its name and not by its number.
  The JSON of the library holds the names, so it stays as it is.
- **The methods that send a file and report progress take the `CancellationToken` before the `IProgress<long>`,** so their last parameters are now `cancellationToken` and `progress`.
  A call that passes the progress by position, also `null` for none, has to put the token in front of it, or name the argument `progress:`.
  A call that names `progress:` and `cancellationToken:`, or passes neither, stays as it is.
  A class of your own that implements one of these interfaces, such as a test double, has to take the new order.
  Build compiled code again, because it looks for the old signature.
- **Each class of the library logs under its own category,** the full name of the class, such as `AzuraCast.Api.Http.AzuraCastHttpSender`, instead of the one category `AzuraCast.Api`.
  A filter in the configuration, such as `Logging:LogLevel:AzuraCast.Api`, covers all of them, because Microsoft.Extensions.Logging matches a category by its prefix.
  Code that compares the category with `AzuraCast.Api` exactly, such as a filter function, a logger provider of your own or a query on stored logs, has to check for the prefix `AzuraCast.Api.` instead.
  The IDs and names of the events, and the names of the activity source and the meter, stay as they are.
- **`AzuraCastWebhookPayload.DefaultMaxBytes` is a property and no longer a constant,** and `ParseAsync` takes `long? maxBytes = null`, where `null` stands for that limit.
  Code that uses `DefaultMaxBytes` where C# asks for a constant, such as a `const`, the default value of a parameter, an attribute or a `case` label, has to use a value of its own or read the property at run time.
  A call of `ParseAsync`, with a limit or without one, stays as it is, but a delegate that is assigned `ParseAsync` itself has to declare the limit as `long?`.
  Build compiled code again, because it looks for the old signature.

### Added

- `StartOfWeek`, the first day of the week in the web interface, on `AzuraCastUser`, `AzuraCastAdminUserWithDetails` and `AzuraCastAccountMe` and on the requests that create or change a user or the own account.
- `AzuraCastStationPermission.Sftp`, the station permission `manage station sftp users`.

### Changed

- The calls of `client.Station(...).SftpUsers` need the station permission `manage station sftp users` on AzuraCast 0.24.4, instead of `manage station media`.
  The update of AzuraCast gives it to every role that may delete the media of the station, so give it to any other role whose key manages SFTP users.

## [0.24.3.2] - 2026-12-28

### Breaking

- **This version breaks code that uses the public area, although only its fourth number rises.**
  The area `client.Public` is now `client.PublicApi`, and its namespace `AzuraCast.Api.Public` is now `AzuraCast.Api.PublicApi`, with `NowPlaying` and `Stations` below it.
  `Public` is a reserved word in Visual Basic, where the old name needed brackets.
  Replace both names in your code.
  The types and the methods keep their names.

## [0.24.3.1] - 2026-12-25

### Changed

- **A log that takes a whole exception of the library now also holds text of the server,** which is untrusted, without a change of your code.
  `ToString()` shows every property that has a value, `ExtraData` included, which it left out until now and which can hold a stack trace of the server.
  The API key, the host, the query and the cookie value of the request are removed from the server's text, and a value stays on one line and is cut after 500 characters.
  Log `Message` where only the short form belongs.
- An asynchronous method throws the error of a `null` argument, a bad path value or a range without a start at the call, no longer at its `await`.
  A numeric ID of zero or less still throws at the `await`.
- The text of a record leaves out passwords, keys and tokens.

### Fixed

- `MaxResponseContentBufferSize` of the HTTP client now limits the text and JSON answers that the library reads, and a longer one throws an `AzuraCastTransportException`.
  Downloads and the live feed have no limit, and nothing changes for a client without a limit of its own.
- A download whose file name is no valid UTF-8 has no `FileName`, instead of a name with replacement characters.

## [0.24.3] - 2026-12-24

### Added

- The first release, for AzuraCast 0.24.3.

[Unreleased]: https://github.com/Sella-GH/AzuraCast.NET/compare/v0.24.5...HEAD
[0.24.5]: https://github.com/Sella-GH/AzuraCast.NET/releases/tag/v0.24.5
[0.24.4]: https://github.com/Sella-GH/AzuraCast.NET/releases/tag/v0.24.4
[0.24.3.2]: https://github.com/Sella-GH/AzuraCast.NET/releases/tag/v0.24.3.2
[0.24.3.1]: https://github.com/Sella-GH/AzuraCast.NET/releases/tag/v0.24.3.1
[0.24.3]: https://github.com/Sella-GH/AzuraCast.NET/releases/tag/v0.24.3
