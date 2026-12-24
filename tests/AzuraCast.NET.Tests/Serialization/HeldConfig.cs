namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The object of an <see cref="ObjectHolder"/>.
/// </summary>
internal sealed record class HeldConfig
{
    public string? Url { get; init; }
}
