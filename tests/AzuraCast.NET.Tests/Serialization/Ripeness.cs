namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// An enum without a converter of its own, which options without a string converter write as a number.
/// </summary>
internal enum Ripeness
{
    Green,
    Ripe
}
