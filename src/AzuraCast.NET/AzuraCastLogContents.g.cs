// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_LogContents</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastLogContents
{
    /// <summary>
    /// The <c language="text">contents</c> property of the AzuraCast API.
    /// </summary>
    public required string Contents { get; init; }

    /// <summary>
    /// Whether the contents are the whole file, as for a configuration file.
    /// </summary>
    /// <remarks>
    /// It is false for every log that grows, also when nothing follows the contents.
    /// </remarks>
    public required bool Eof { get; init; }

    /// <summary>
    /// The position in bytes at which the log ended when it was read, which the next read takes as its position.
    /// </summary>
    /// <remarks>
    /// The contents come without the line break at their end.
    /// When more than a mebibyte follows the position of a read, the contents are only the last mebibyte, without its first line.
    /// A read with a position past the end of the log gives no text and the position of the end.
    /// A file that is read as a whole has no position.
    /// </remarks>
    public long? Position { get; init; }
}
