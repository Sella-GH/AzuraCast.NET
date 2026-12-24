using System.IO;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Reads the stream of a download or of an answer to its end as text.
/// </summary>
internal static class StreamText
{
    /// <summary>
    /// Reads a stream to its end as UTF-8 text and disposes it.
    /// </summary>
    /// <param name="stream">The stream.</param>
    /// <returns>The text.</returns>
    public static async Task<string> ReadAsync(Stream stream)
    {
        using StreamReader reader = new(stream);
        return await reader.ReadToEndAsync(TestContext.Current.CancellationToken);
    }

    /// <summary>
    /// Reads a stream to its end as UTF-8 text and leaves it open.
    /// </summary>
    /// <param name="stream">The stream.</param>
    /// <returns>The text.</returns>
    public static async Task<string> ReadLeavingOpenAsync(Stream stream)
    {
        using StreamReader reader = new(stream, leaveOpen: true);
        return await reader.ReadToEndAsync(TestContext.Current.CancellationToken);
    }
}
