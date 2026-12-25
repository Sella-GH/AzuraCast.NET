using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;

namespace AzuraCast.Api.Http;

/// <summary>
/// The content of a file part of an upload: its media type, its file name and the report of the bytes that were sent.
/// </summary>
internal abstract class AzuraCastFileContent : HttpContent
{
    internal const string InvalidMediaTypeMessage = "The media type of the file is not valid.";
    internal const string DispositionHeader = "Content-Disposition";

    private TimeProvider? _clock;
    private Action<long, TimeSpan>? _sent;

    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastFileContent"/> class.
    /// </summary>
    /// <param name="contentType">The media type of the file, or <see langword="null"/> for <c language="text">application/octet-stream</c>. The request builder has already chosen one from the file name where the extension is known.</param>
    /// <exception cref="System.ArgumentException">The media type is not valid.</exception>
    protected AzuraCastFileContent(string? contentType)
    {
        if (!MediaTypeHeaderValue.TryParse(contentType ?? MediaTypeNames.Application.Octet, out MediaTypeHeaderValue? mediaType))
            throw new ArgumentException(InvalidMediaTypeMessage, nameof(contentType));

        Headers.ContentType = mediaType;
    }

    /// <summary>
    /// Adds the file to a form, with its name in plain UTF-8.
    /// </summary>
    /// <param name="form">The form, which owns the content from then on.</param>
    /// <param name="name">The name of the part.</param>
    /// <param name="fileName">The name of the file.</param>
    public void AddTo(MultipartFormDataContent form, string name, string fileName)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        form.Add(this, name);

        // The overload with a file name writes one outside ASCII as an encoded word, which PHP takes for the name itself, and refuses a quotation mark.
        // PHP removes the backslash escapes, and a line break has no escape that it reads.
        string escaped = fileName
            .Replace("""\""", """\\""", StringComparison.Ordinal)
            .Replace("\"", "\\\"", StringComparison.Ordinal)
            .Replace("\r", "%0D", StringComparison.Ordinal)
            .Replace("\n", "%0A", StringComparison.Ordinal);
        Headers.Remove(DispositionHeader);
        Headers.TryAddWithoutValidation(DispositionHeader, $"form-data; name={name}; filename=\"{escaped}\"");
        form.HeaderEncodingSelector = static (_, _) => Encoding.UTF8;
    }

    /// <summary>
    /// Reports the bytes of a copy when it ends, which the sender asks for only while <c language="text">Debug</c> is on.
    /// </summary>
    /// <param name="clock">The clock that measures the copy.</param>
    /// <param name="sent">Receives the number of bytes copied and the time the copy took.</param>
    public virtual void ReportSent(TimeProvider clock, Action<long, TimeSpan> sent)
    {
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(sent);

        _clock = clock;
        _sent = sent;
    }

    /// <summary>
    /// Takes the time at which a copy starts.
    /// </summary>
    /// <returns>The timestamp for <see cref="ReportCopied"/>.</returns>
    protected long StartCopy()
        => _clock?.GetTimestamp() ?? 0;

    /// <summary>
    /// Reports a copy that has ended, when a report was asked for.
    /// </summary>
    /// <param name="bytes">The number of bytes copied.</param>
    /// <param name="started">The timestamp from <see cref="StartCopy"/>.</param>
    protected void ReportCopied(long bytes, long started)
    {
        if (_sent is null || _clock is null)
            return;

        try
        {
            _sent(bytes, _clock.GetElapsedTime(started));
        }
#pragma warning disable CA1031, RCS1075 // The block drops any failure of the record on purpose (2026-12-16).
        catch (Exception)
#pragma warning restore CA1031, RCS1075
        {
            // A log provider that throws must not fail an upload whose bytes were sent.
        }
    }
}
