using System;
using System.Collections.ObjectModel;
using System.Text.Json;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Reads the JSON body of an error answer as <c language="text">Api_Error</c> or, failing that, as <c language="text">Api_Status</c>.
/// </summary>
internal static class AzuraCastErrorBodyParser
{
    /// <summary>
    /// Tries to read the body, and no input makes it throw.
    /// </summary>
    /// <param name="body">The bytes of a body that the content type labels as JSON.</param>
    /// <returns>The error body, or <see langword="null"/> when the body is empty, is JSON <c language="text">null</c> or fits neither shape.</returns>
    public static AzuraCastErrorBody? Parse(ReadOnlySpan<byte> body)
    {
        if (body.IsEmpty)
            return null;

        try
        {
            AzuraCastError? error = JsonSerializer.Deserialize(body, AzuraCastJsonContext.Default.AzuraCastError);
            return (error is null) ? null : From(error);
        }
        catch (JsonException)
        {
            return ParseStatus(body);
        }
    }

    private static AzuraCastErrorBody? ParseStatus(ReadOnlySpan<byte> body)
    {
        try
        {
            AzuraCastStatus? status = JsonSerializer.Deserialize(body, AzuraCastJsonContext.Default.AzuraCastStatus);
            return (status is null) ? null : From(status);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static AzuraCastErrorBody From(AzuraCastError error)
        => new()
        {
            Type = error.Type,
            Code = error.Code,
            Message = error.Message,
            FormattedMessage = error.FormattedMessage,
            ExtraData = error.ExtraData
        };

    private static AzuraCastErrorBody From(AzuraCastStatus status)
        => new()
        {
            Message = status.Message,
            FormattedMessage = status.FormattedMessage,
            ExtraData = ReadOnlyDictionary<string, JsonElement>.Empty
        };
}
