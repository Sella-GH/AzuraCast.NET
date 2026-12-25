using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Logging;

/// <summary>
/// A stream that counts its reads.
/// </summary>
internal sealed class FakeLoggingCountingStream(byte[] bytes) : MemoryStream(bytes)
{
    public int Reads { get; private set; }

    public override int Read(byte[] buffer, int offset, int count)
    {
        Reads++;
        return base.Read(buffer, offset, count);
    }

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        Reads++;
        return await base.ReadAsync(buffer, cancellationToken).ConfigureAwait(false);
    }
}
