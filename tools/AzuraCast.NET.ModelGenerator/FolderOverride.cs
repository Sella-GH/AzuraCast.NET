namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The folder of a model family. See <see cref="GeneratorRules.FolderOverrides"/>.
/// </summary>
internal sealed record class FolderOverride
{
    /// <summary>
    /// The start of the type names.
    /// </summary>
    public required string Prefix { get; init; }

    /// <summary>
    /// The folder, relative to the library project.
    /// </summary>
    public required string Folder { get; init; }
}
