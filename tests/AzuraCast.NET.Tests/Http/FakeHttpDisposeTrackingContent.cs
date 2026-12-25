using System.Net.Http;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The content of a fake answer that records whether it was disposed, which a response does when it is disposed.
/// </summary>
/// <param name="data">The bytes of the content, or <see langword="null"/> for none.</param>
internal sealed class FakeHttpDisposeTrackingContent(byte[]? data = null) : ByteArrayContent(data ?? [])
{
    public bool IsDisposed { get; private set; }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            IsDisposed = true;

        base.Dispose(disposing);
    }
}
