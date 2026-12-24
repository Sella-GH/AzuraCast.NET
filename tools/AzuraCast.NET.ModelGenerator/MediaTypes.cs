using System;
using System.Collections.Generic;

using Microsoft.OpenApi;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Reads the media types of a request body or an answer.
/// </summary>
internal static class MediaTypes
{
    /// <summary>
    /// Tells whether a media type is JSON data, such as <c language="text">application/json</c> or <c language="text">application/problem+json</c>.
    /// </summary>
    public static bool IsJson(string mediaType)
    {
        ArgumentNullException.ThrowIfNull(mediaType);

        return mediaType.Contains("json", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// The schema of the first JSON media type that has one, or <see langword="null"/>.
    /// </summary>
    public static IOpenApiSchema? JsonSchemaOf(IDictionary<string, IOpenApiMediaType>? content)
    {
        if (content is null)
            return null;

        foreach ((string mediaType, IOpenApiMediaType media) in content)
        {
            if (IsJson(mediaType) && media.Schema is not null)
                return media.Schema;
        }

        return null;
    }
}
