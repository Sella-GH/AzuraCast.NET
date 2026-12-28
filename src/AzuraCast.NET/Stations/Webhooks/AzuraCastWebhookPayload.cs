using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Stations.Webhooks;

/// <summary>
/// Reads the body of a call that the generic webhook of AzuraCast sends, the now-playing object of the station.
/// </summary>
/// <remarks>
/// AzuraCast sends no signature and names the trigger in no header or field, so the endpoint that receives the call protects itself.
/// The body tells <see cref="AzuraCastNowPlaying.IsOnline"/>, <see cref="AzuraCastNowPlayingLive.IsLive"/>, the listeners and the song, and a trigger is told from the change of these values.
/// The library hosts no endpoint.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/receive-webhooks.html">Receive AzuraCast webhooks</seealso>
public static class AzuraCastWebhookPayload
{
    /// <summary>
    /// The default limit of <see cref="ParseAsync"/> for the length of a body, 1 MiB, far above the size of a now-playing object.
    /// </summary>
    [SuppressMessage("Major Code Smell", "S2339:Public constant members should not be used", Justification = "A property in place of the constant breaks callers, who may use it where only a constant is allowed, so it waits for the next AzuraCast version (2026-12-25).")]
    public const long DefaultMaxBytes = 1024 * 1024;

    /// <summary>
    /// The most bytes of a body that its excerpt is cut from, enough for the characters of a full excerpt in any UTF-8 encoding.
    /// </summary>
    private const int ExcerptBytes = AzuraCastResponseExcerpt.MaxLength * 4;

    /// <summary>
    /// Reads a webhook body.
    /// </summary>
    /// <param name="utf8Json">The body of the call, as UTF-8 JSON.</param>
    /// <returns>The now-playing object the body carries.</returns>
    /// <exception cref="Errors.AzuraCastResponseFormatException">The body is empty, is no JSON or is not a now-playing object, and the inner exception is the <see cref="System.Text.Json.JsonException"/>, if any.</exception>
    public static AzuraCastNowPlaying Parse(ReadOnlySpan<byte> utf8Json)
    {
        try
        {
            return JsonSerializer.Deserialize(utf8Json, AzuraCastJsonContext.Default.AzuraCastNowPlaying)
                ?? throw CreateFormatException(utf8Json, inner: null);
        }
        catch (JsonException exception)
        {
            throw CreateFormatException(utf8Json, exception);
        }
    }

    /// <summary>
    /// Reads a webhook body from a stream, such as the request body of an endpoint.
    /// </summary>
    /// <param name="utf8Json">The stream of the body, as UTF-8 JSON, which the call reads to its end and leaves open.</param>
    /// <param name="maxBytes">The most bytes the body may have, <see cref="DefaultMaxBytes"/> by default, of which the call reads at most one byte more.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The now-playing object the body carries.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="utf8Json"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentOutOfRangeException"><paramref name="maxBytes"/> is not positive.</exception>
    /// <exception cref="Errors.AzuraCastResponseFormatException">The body is longer than <paramref name="maxBytes"/>, or it is empty, is no JSON or is not a now-playing object, and the inner exception is the <see cref="System.Text.Json.JsonException"/>, if any.</exception>
    /// <exception cref="System.OperationCanceledException">The token was cancelled.</exception>
    public static Task<AzuraCastNowPlaying> ParseAsync(Stream utf8Json, long maxBytes = DefaultMaxBytes, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(utf8Json);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxBytes);

        return ParseCoreAsync(utf8Json, maxBytes, cancellationToken);
    }

    private static async Task<AzuraCastNowPlaying> ParseCoreAsync(Stream utf8Json, long maxBytes, CancellationToken cancellationToken)
    {
        if (utf8Json.CanSeek && utf8Json.Length - utf8Json.Position > maxBytes)
            throw CreateTooLongException();

        MemoryStream body = new();
        await using (body.ConfigureAwait(false))
        {
            byte[] chunk = ArrayPool<byte>.Shared.Rent(81920);
            try
            {
                while (true)
                {
                    int request = Convert.ToInt32(long.Min(chunk.Length - 1L, maxBytes - body.Length)) + 1;
                    int read = await utf8Json.ReadAsync(chunk.AsMemory(0, request), cancellationToken).ConfigureAwait(false);
                    if (read is 0)
                        break;

                    await body.WriteAsync(chunk.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                    if (body.Length > maxBytes)
                        throw CreateTooLongException();
                }
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(chunk);
            }

            return (body.TryGetBuffer(out ArraySegment<byte> buffer)) ? Parse(buffer) : Parse(body.ToArray());
        }
    }

    private static AzuraCastResponseFormatException CreateTooLongException()
        => new("The body of an AzuraCast webhook is longer than the limit.");

    private static AzuraCastResponseFormatException CreateFormatException(ReadOnlySpan<byte> utf8Json, JsonException? inner)
    {
        ReadOnlySpan<byte> head = utf8Json[..int.Min(utf8Json.Length, ExcerptBytes)];
        string text = Encoding.UTF8.GetString(head);
        string visible = (head.Length < utf8Json.Length) ? text.TrimEnd('\uFFFD') : text;

        string excerpt = AzuraCastText.CollapseWhitespace(visible, AzuraCastResponseExcerpt.MaxLength);
        return new AzuraCastResponseFormatException("The body is not the now-playing object of an AzuraCast webhook.", inner)
        {
            ResponseExcerpt = (excerpt.Length is 0) ? null : excerpt
        };
    }
}
