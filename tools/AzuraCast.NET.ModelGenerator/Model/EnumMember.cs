namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// One member of a generated enum.
/// </summary>
internal sealed record class EnumMember
{
    /// <summary>
    /// The C# member name.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The string on the wire, or for an integer enum the number as text.
    /// </summary>
    public required string WireValue { get; init; }

    /// <summary>
    /// The number of a member of an integer enum, otherwise <see langword="null"/>.
    /// </summary>
    public required long? IntegerValue { get; init; }
}
