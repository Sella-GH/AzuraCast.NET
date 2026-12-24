namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// One file the generator writes: its path relative to the library project and its content.
/// </summary>
internal sealed record class GeneratedFile
{
    /// <summary>
    /// The path with forward slashes, relative to <c language="text">src/AzuraCast.NET/</c>.
    /// </summary>
    public required string RelativePath { get; init; }

    /// <summary>
    /// The content with CRLF line endings.
    /// </summary>
    public required string Content { get; init; }
}
