using System.Collections.Generic;

using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A log provider whose loggers throw for the given event IDs, to prove that a failing record changes no result of the library.
/// </summary>
/// <param name="failingIds">The event IDs that make the logger throw.</param>
internal sealed class FakeLoggingThrowingProvider(params int[] failingIds) : ILoggerProvider
{
    private readonly HashSet<int> _failingIds = [.. failingIds];

    /// <inheritdoc/>
    public ILogger CreateLogger(string categoryName)
        => new FakeLoggingThrowingLogger(_failingIds);

    /// <inheritdoc/>
    public void Dispose()
    {
        // The loggers hold nothing to release.
    }
}
