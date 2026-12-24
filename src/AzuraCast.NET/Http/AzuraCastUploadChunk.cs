using System;
using System.Globalization;
using System.Net.Http;
using System.Text;

namespace AzuraCast.Api.Http;

/// <summary>
/// One chunk of an upload, as the Flow protocol of AzuraCast describes it.
/// </summary>
internal sealed record class AzuraCastUploadChunk
{
    /// <summary>
    /// Gets the identifier that every chunk of one upload carries, under which the server collects them.
    /// </summary>
    public required string Identifier { get; init; }

    /// <summary>
    /// Gets the number of the chunk, from one.
    /// </summary>
    public required int Number { get; init; }

    /// <summary>
    /// Gets the number of chunks, which is true only on the last chunk and on the earlier ones merely greater than their own number.
    /// </summary>
    public required int TotalChunks { get; init; }

    /// <summary>
    /// Gets the size of the file, which on a chunk before the last is the number of bytes up to its end.
    /// </summary>
    public required long TotalSize { get; init; }

    /// <summary>
    /// Gets the bytes of the chunk.
    /// </summary>
    public required ReadOnlyMemory<byte> Data { get; init; }

    /// <summary>
    /// Gets a value that tells whether the server builds the file when it receives this chunk.
    /// </summary>
    public bool IsLast
        => Number == TotalChunks;

    /// <summary>
    /// Gets a value that tells whether the chunk is the whole file, which goes as a plain upload without the fields of the protocol.
    /// </summary>
    public bool IsWholeFile
        => Number is 1 && IsLast;

    /// <summary>
    /// Adds the text parts of the protocol to a multipart body.
    /// </summary>
    /// <param name="form">The body that takes the parts.</param>
    /// <param name="fileName">The name of the file.</param>
    public void AddFields(MultipartFormDataContent form, string fileName)
    {
        ArgumentNullException.ThrowIfNull(form);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        Add(form, "flowChunkNumber", Number.ToString(CultureInfo.InvariantCulture));
        Add(form, "flowTotalChunks", TotalChunks.ToString(CultureInfo.InvariantCulture));
        Add(form, "flowIdentifier", Identifier);
        Add(form, "flowCurrentChunkSize", Data.Length.ToString(CultureInfo.InvariantCulture));
        Add(form, "flowTotalSize", TotalSize.ToString(CultureInfo.InvariantCulture));
        Add(form, "flowFilename", fileName);
    }

#pragma warning disable CA2000 // The form owns the parts it holds and disposes them (2026-12-22).
    private static void Add(MultipartFormDataContent form, string name, string value)
        => form.Add(new StringContent(value, Encoding.UTF8), name);
#pragma warning restore CA2000
}
