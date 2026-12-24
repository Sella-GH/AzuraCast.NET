// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_ToastNotification</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastToastNotification
{
    /// <summary>
    /// The <c language="text">message</c> property of the AzuraCast API.
    /// </summary>
    public required string Message { get; init; }

    /// <summary>
    /// The <c language="text">title</c> property of the AzuraCast API.
    /// </summary>
    public string? Title { get; init; }

    /// <summary>
    /// The <c language="text">variant</c> property of the AzuraCast API.
    /// </summary>
    public required AzuraCastFlashLevel Variant { get; init; }
}
