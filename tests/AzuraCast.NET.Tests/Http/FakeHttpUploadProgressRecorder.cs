using System;
using System.Collections.Generic;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// A progress object that records every value in the order of the reports, on the thread that reports, unlike <see cref="Progress{T}"/>.
/// </summary>
/// <param name="onReport">What happens after a value is recorded, such as a failure of the caller's object.</param>
internal sealed class FakeHttpUploadProgressRecorder(Action<long>? onReport = null) : IProgress<long>
{
    private readonly List<long> _values = [];

    public IReadOnlyList<long> Values
        => _values;

    public void Report(long value)
    {
        _values.Add(value);
        onReport?.Invoke(value);
    }
}
