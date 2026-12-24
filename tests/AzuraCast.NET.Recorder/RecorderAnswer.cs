using System.Net.Http;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// The answer of the server to one request.
/// </summary>
internal sealed record class RecorderAnswer
{
    /// <summary>
    /// The response, which the receiver disposes.
    /// </summary>
    public required HttpResponseMessage Response { get; init; }

    /// <summary>
    /// The text of its body.
    /// </summary>
    public required string Text { get; init; }
}
