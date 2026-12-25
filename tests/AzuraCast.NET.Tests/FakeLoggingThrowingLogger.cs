using System;
using System.Collections.Generic;

using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A logger that throws for the given event IDs.
/// </summary>
internal sealed class FakeLoggingThrowingLogger(HashSet<int> failingIds) : ILogger
{
    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull
        => null;

    public bool IsEnabled(LogLevel logLevel)
        => true;

    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (failingIds.Contains(eventId.Id))
            throw new InvalidOperationException("The provider fails on this event.");
    }
}
