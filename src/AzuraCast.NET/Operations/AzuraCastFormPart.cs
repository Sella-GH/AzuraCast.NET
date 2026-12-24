namespace AzuraCast.Api.Operations;

/// <summary>
/// One part of a <c language="text">multipart/form-data</c> body.
/// </summary>
/// <param name="name">The name of the part.</param>
/// <param name="isFile">Whether the part is a file (a stream), not a text.</param>
/// <param name="isRequired">Whether the document requires the part.</param>
internal sealed class AzuraCastFormPart(string name, bool isFile, bool isRequired)
{
    /// <summary>
    /// Gets the name of the part.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Gets a value that tells whether the part is a file.
    /// </summary>
    public bool IsFile { get; } = isFile;

    /// <summary>
    /// Gets a value that tells whether the document requires the part.
    /// </summary>
    public bool IsRequired { get; } = isRequired;
}
