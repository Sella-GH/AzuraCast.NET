using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// A content that fails the test when something reads it.
/// </summary>
internal sealed class FakeLoggingThrowingContent : HttpContent
{
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        => throw new InvalidOperationException("The content must not be touched.");

    protected override bool TryComputeLength(out long length)
        => throw new InvalidOperationException("The content must not be touched.");
}
