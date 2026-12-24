// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Status</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastStatus
{
    /// <summary>
    /// The <c language="text">success</c> property of the AzuraCast API.
    /// </summary>
    /// <example>true</example>
    public required bool Success { get; init; }

    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    /// <example>Changes saved successfully.</example>
    public required string Message { get; init; }

    /// <summary>
    /// The <c language="text">formatted_message</c> property of the AzuraCast API.
    /// </summary>
    /// <example>&lt;b&gt;Changes saved successfully.&lt;/b&gt;</example>
    public required string FormattedMessage { get; init; }
}
