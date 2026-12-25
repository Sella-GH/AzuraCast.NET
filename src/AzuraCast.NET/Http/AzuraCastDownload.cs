using System;
using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Unicode;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api.Http;

/// <summary>
/// A download or an image that the server is still sending: the stream to read and what the response headers say about it.
/// </summary>
/// <remarks>
/// The result owns the HTTP response, so the stream stays readable until the result is disposed.
/// Dispose it when the stream has been read.
/// Its properties do not change, so several threads can read them, but the stream has one position, so only one thread at a time reads or disposes the download.
/// While <c language="text">Debug</c> logging is on, the library counts the bytes that the caller reads from <see cref="Stream"/> for its log event, and the stream is a read-only view of the response stream that behaves the same.
/// </remarks>
public sealed class AzuraCastDownload : IAsyncDisposable, IDisposable
{
    private const string FileNameStart = "attachment; filename=";
    private static readonly SearchValues<char> InvalidFileNameCharacters = SearchValues.Create("\"<>|:*?\\/");
    private readonly HttpResponseMessage _response;

    [SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "The counter is the Stream property, which the caller or DisposeAsync disposes with the response (2026-12-16).")]
    private readonly AzuraCastCountingStream? _counter;

    private Action<long>? _closed;

    internal AzuraCastDownload(HttpResponseMessage response, Stream stream, Action<long>? closed = null)
    {
        ArgumentNullException.ThrowIfNull(response);
        ArgumentNullException.ThrowIfNull(stream);

        _response = response;
        if (closed is null)
        {
            Stream = stream;
        }
        else
        {
            _counter = new AzuraCastCountingStream(stream);
            _closed = closed;
            Stream = _counter;
        }

        ContentType = response.Content.Headers.ContentType?.MediaType;
        ContentLength = response.Content.Headers.ContentLength;
        FileName = ReadFileName(ReadHeaderFileName(response.Content.Headers));
    }

    /// <summary>
    /// Gets the stream of the content, which the server sends while it is read.
    /// </summary>
    public Stream Stream { get; }

    /// <summary>
    /// Gets the media type of the content, or <see langword="null"/> when the server sent none.
    /// </summary>
    public string? ContentType { get; }

    /// <summary>
    /// Gets the length of the content in bytes, or <see langword="null"/> when the server did not send it.
    /// </summary>
    public long? ContentLength { get; }

    /// <summary>
    /// Gets the file name of the content without any directory, or <see langword="null"/> when the server sent none, a dot segment or a name with a character that some file system refuses.
    /// </summary>
    /// <remarks>
    /// The check does not depend on the operating system.
    /// A name with a control character or a character that is invalid on Windows or on Unix, or the name <c language="text">.</c> or <c language="text">..</c>, gives <see langword="null"/>.
    /// So does a name without quotation marks whose bytes are no valid UTF-8, which the library reads as UTF-8, because AzuraCast sends it so.
    /// </remarks>
    public string? FileName { get; }

    /// <summary>
    /// Gets whether the sender asked for the raw data in the <c language="text">Trace</c> records of the request that opened this download.
    /// </summary>
    internal bool IsSensitiveDataLogged
        => _response.RequestMessage is { } request && AzuraCastRequestOptions.IsSensitiveDataLogged(request);

    /// <summary>
    /// Gets the API key of the connection of the request, which no exception of the library repeats, or <see langword="null"/> for none.
    /// </summary>
    internal string? ApiKey
        => (_response.RequestMessage is { } request) ? AzuraCastRequestOptions.GetApiKey(request) : null;

    /// <summary>
    /// Gets the API key of the connection that the Trace records of this download hide, or <see langword="null"/> while the switch for sensitive data is on.
    /// </summary>
    internal string? HiddenApiKey
        => (_response.RequestMessage is { } request) ? AzuraCastRequestOptions.GetHiddenApiKey(request) : null;

    /// <summary>
    /// Releases the stream and the response.
    /// </summary>
    public void Dispose()
    {
        using (_response)
        {
            ReportClosed();
        }
    }

    /// <summary>
    /// Releases the stream and the response.
    /// </summary>
    /// <returns>A task that completes when both are released.</returns>
    public async ValueTask DisposeAsync()
    {
        using (_response)
        {
            await Stream.DisposeAsync().ConfigureAwait(false);
            ReportClosed();
        }
    }

    private void ReportClosed()
    {
        if (Interlocked.Exchange(ref _closed, value: null) is not { } closed)
            return;

        try
        {
            closed(_counter?.BytesRead ?? 0);
        }
#pragma warning disable CA1031, RCS1075 // The block drops any failure of the record on purpose (2026-12-16).
        catch (Exception)
#pragma warning restore CA1031, RCS1075
        {
            // A log provider that throws must not make the release of a download fail.
        }
    }

    private static string? ReadHeaderFileName(HttpContentHeaders headers)
    {
        // AzuraCast writes the name of a playlist export without quotation marks and in UTF-8, which is no valid header, so the framework gives no name for one with a bracket, a comma or a letter outside ASCII.
        if (headers.NonValidated.TryGetValues(AzuraCastFileContent.DispositionHeader, out HeaderStringValues values))
        {
            string value = values.ToString();
            string name = (value.StartsWith(FileNameStart, StringComparison.Ordinal))
                ? value[FileNameStart.Length..].Trim()
                : string.Empty;

            if (name is [not '"', ..] && !name.Contains('=', StringComparison.Ordinal))
            {
                byte[] bytes = Encoding.Latin1.GetBytes(name);

                // A decoder that accepts wrong bytes puts another character in their place, and the name would not be the server's.
                return (Utf8.IsValid(bytes)) ? Encoding.UTF8.GetString(bytes) : null;
            }
        }

        ContentDispositionHeaderValue? disposition = headers.ContentDisposition;
        return disposition?.FileNameStar ?? disposition?.FileName?.Trim('"');
    }

    private static string? ReadFileName(string? headerValue)
    {
        if (string.IsNullOrEmpty(headerValue))
            return null;

        string name = headerValue[(headerValue.AsSpan().LastIndexOfAny('/', '\\') + 1)..];
        ReadOnlySpan<char> characters = name.AsSpan();
        bool hasControlCharacter = characters.IndexOfAnyInRange('\0', '\u001f') is >= 0 || characters.IndexOfAnyInRange('\u007f', '\u009f') is >= 0;
        bool isInvalid = characters.IsEmpty || AzuraCastPathArgument.IsDotSegment(name) || characters.IndexOfAny(InvalidFileNameCharacters) is >= 0 || hasControlCharacter;
        return (isInvalid) ? null : name;
    }
}
