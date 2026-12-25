using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Reads the start of a response body into a buffer.
/// </summary>
/// <remarks>
/// The exceptions that quote an excerpt of a body use it, and so does the read of a status answer, which is small and whose failure form needs the same bytes.
/// A body longer than <see cref="MaxBytes"/> is cut there.
/// </remarks>
internal static class AzuraCastBodyReader
{
    /// <summary>
    /// The most bytes of a body that the library reads into a buffer.
    /// </summary>
    internal const int MaxBytes = 64 * 1024;

    /// <summary>
    /// Reads at most <see cref="MaxBytes"/> bytes from the start of the content.
    /// </summary>
    /// <param name="content">The content of the answer.</param>
    /// <param name="buffer">The buffer to fill, at least <see cref="MaxBytes"/> long.</param>
    /// <param name="cancellationToken">The token that stops the read.</param>
    /// <returns>The number of bytes in the buffer.</returns>
    /// <exception cref="System.ArgumentOutOfRangeException">The buffer is shorter than <see cref="MaxBytes"/>.</exception>
    /// <exception cref="System.IO.IOException">The connection failed while the body was read.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled while the body was read.</exception>
    public static Task<int> ReadStartAsync(HttpContent content, byte[] buffer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentNullException.ThrowIfNull(buffer);
#pragma warning disable S3236 // The name is the parameter, not the expression of the length (2026-12-18).
        ArgumentOutOfRangeException.ThrowIfLessThan(buffer.Length, MaxBytes, nameof(buffer));
#pragma warning restore S3236

        return ReadStartCoreAsync(content, buffer, cancellationToken);
    }

    private static async Task<int> ReadStartCoreAsync(HttpContent content, byte[] buffer, CancellationToken cancellationToken)
    {
        Stream stream = await content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        await using (stream.ConfigureAwait(false))
        {
            int total = 0;
            while (total is < MaxBytes)
            {
                int read = await stream.ReadAsync(buffer.AsMemory(total, MaxBytes - total), cancellationToken).ConfigureAwait(false);
                if (read is 0)
                    break;

                total += read;
            }

            return total;
        }
    }
}
