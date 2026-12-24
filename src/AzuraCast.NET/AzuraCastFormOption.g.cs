// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Text.Json;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Form_Option</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastFormOption
{
    /// <summary>
    /// The <c language="text">value</c> property of the AzuraCast API.
    /// </summary>
    public JsonElement? Value { get; init; }

    /// <summary>
    /// The <c language="text">text</c> property of the AzuraCast API.
    /// </summary>
    public required string Text { get; init; }

    /// <summary>
    /// The <c language="text">description</c> property of the AzuraCast API.
    /// </summary>
    public string? Description { get; init; }
}
