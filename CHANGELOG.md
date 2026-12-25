# Changelog

All notable changes to this project are documented in this file.
The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
The version of the package is the version of the AzuraCast release that it covers, with an optional fourth number for a fix of the library alone ([the version scheme](docs/500-operations/025-releases.md#the-version-scheme)).

## [Unreleased]

### Changed

- An asynchronous method throws the error of a `null` argument, a bad path value or a range without a start at the call, no longer at its `await`.
  A numeric ID of zero or less still throws at the `await`.
- `ToString()` of an exception of the library also shows every property that has a value, the text of the server included, which is untrusted.
  A log of yours that takes the whole exception now holds that text, so log `Message` where it must not.
  A value stays on one line and is cut after 500 characters, and the API key, the host, the query and the cookie value of the request are removed from the server's text.
- The text of a record leaves out passwords, keys and tokens.

### Fixed

- `MaxResponseContentBufferSize` of the HTTP client now limits the text and JSON answers that the library reads, and a longer one throws an `AzuraCastTransportException`.
  Downloads and the live feed have no limit, and nothing changes for a client without a limit of its own.
- A download whose file name is no valid UTF-8 has no `FileName`, instead of a name with replacement characters.

## [0.24.3] - 2026-12-24

### Added

- The first release, for AzuraCast 0.24.3.

[Unreleased]: https://github.com/Sella-GH/AzuraCast.NET/compare/v0.24.3...HEAD
[0.24.3]: https://github.com/Sella-GH/AzuraCast.NET/releases/tag/v0.24.3
