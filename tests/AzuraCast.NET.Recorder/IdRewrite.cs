using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// One ID of a resource that the recording created, and where its real value is replaced.
/// </summary>
[StructLayout(LayoutKind.Auto)]
internal readonly record struct IdRewrite
{
    /// <summary>
    /// Gets the value that the server gave.
    /// </summary>
    public required string Real { get; init; }

    /// <summary>
    /// Gets the value that the fixtures show.
    /// </summary>
    public required string Fixed { get; init; }

    /// <summary>
    /// Gets where a number is the ID, as the names of the properties and path segments that hold it.
    /// </summary>
    public required IReadOnlyList<string> Contexts { get; init; }
}
