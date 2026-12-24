using System.Collections.Generic;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// A public method of a client interface, as the documentation rules need it.
/// </summary>
internal sealed record class ClientMethod
{
    /// <summary>
    /// The documentation ID of the method, as the member name in the XML documentation file.
    /// </summary>
    public required string Id { get; init; }

    /// <summary>
    /// Whether the method returns something other than <see cref="System.Void"/>, which a <c language="text">returns</c> element describes.
    /// </summary>
    public required bool ReturnsValue { get; init; }
    public required IReadOnlyList<string> Parameters { get; init; }

    /// <summary>
    /// The names of the parameters of type <see cref="long"/>, each an ID that the call refuses when it is zero or less.
    /// </summary>
    public IReadOnlyList<string> IdParameters { get; init; } = [];
}
