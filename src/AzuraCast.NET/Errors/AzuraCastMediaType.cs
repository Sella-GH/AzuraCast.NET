using System;
using System.Net.Mime;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Tells whether a content type labels a JSON body.
/// </summary>
internal static class AzuraCastMediaType
{
    /// <summary>
    /// The text that stands for a missing content type in a message or a log.
    /// </summary>
    internal const string NoContentType = "no content type";

    /// <summary>
    /// Tells whether a media type is <c language="text">application/json</c> or ends in <c language="text">+json</c>.
    /// </summary>
    /// <param name="mediaType">The media type without its parameters, or <see langword="null"/> for none.</param>
    /// <returns><see langword="true"/> when the type labels JSON.</returns>
    public static bool IsJson(string? mediaType)
        => mediaType is not null
            && (mediaType.Equals(MediaTypeNames.Application.Json, StringComparison.OrdinalIgnoreCase) || mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase));
}
