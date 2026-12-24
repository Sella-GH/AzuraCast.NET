namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// What <see cref="OutputWriter"/> changed on disk.
/// </summary>
internal sealed record class WriteSummary
{
    /// <summary>
    /// The files that were created or changed.
    /// </summary>
    public required int Written { get; init; }

    /// <summary>
    /// The generated files that were deleted.
    /// </summary>
    public required int Deleted { get; init; }
}
