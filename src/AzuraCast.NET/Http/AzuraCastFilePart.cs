using System.IO;

namespace AzuraCast.Api.Http;

/// <summary>
/// The file that a request uploads, with the way in which it is sent.
/// </summary>
/// <param name="stream">The readable stream that holds the file.</param>
/// <param name="fileName">The name of the file.</param>
/// <param name="mediaType">The media type of the file, or <see langword="null"/> when the caller named none.</param>
internal sealed class AzuraCastFilePart(Stream stream, string fileName, string? mediaType)
{
    public Stream Stream { get; } = stream;
    public string FileName { get; } = fileName;
    public string? MediaType { get; } = mediaType;
    public bool IsChunked { get; set; }
    public AzuraCastUploadProgress? Progress { get; set; }
}
