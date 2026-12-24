using System.Collections.Generic;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// One call of the operations list: what to send and under which name to save the answer.
/// </summary>
internal sealed class RecorderOperation
{
    /// <summary>
    /// Gets the name of the fixture file without extension.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Gets the HTTP method.
    /// </summary>
    public required string Method { get; init; }

    /// <summary>
    /// Gets the absolute path with its query, such as /api/stations.
    /// </summary>
    /// <remarks>
    /// A name in braces, such as {playlist}, is replaced by the value that an earlier operation captured.
    /// </remarks>
    public required string Path { get; init; }

    /// <summary>
    /// Gets the file with the JSON request body, relative to the operations list, or <see langword="null"/> for no body.
    /// </summary>
    /// <remarks>
    /// A name in braces, such as {role}, is replaced by the value that an earlier operation captured.
    /// </remarks>
    public string? BodyFile { get; init; }

    /// <summary>
    /// Gets a value indicating whether to send the request without an API key, to record the answer for a visitor who is not logged in.
    /// </summary>
    public bool NoKey { get; init; }

    /// <summary>
    /// Gets a value indicating whether to send a made-up, well-formed API key instead of the real one, to record the answer for a key the server does not know.
    /// </summary>
    public bool WrongKey { get; init; }

    /// <summary>
    /// Gets a value indicating whether to send the key of a user with fewer permissions (the configured limited key) instead of the administrator key, to record the answer for a key that lacks the permission.
    /// </summary>
    public bool LimitedKey { get; init; }

    /// <summary>
    /// Gets the file with the JSON object of the user name and the password of a user, relative to the operations list, or <see langword="null"/> to send the API key.
    /// </summary>
    /// <remarks>
    /// The call is sent with a web session of that user and no API key, because AzuraCast creates the first API key of a user only in a session.
    /// An operation that captures the place key under the name limitedKey gives the key to every later operation with <see cref="LimitedKey"/>.
    /// </remarks>
    public string? LoginFile { get; init; }

    /// <summary>
    /// Gets the file to send as a multipart form, relative to the operations list, or <see langword="null"/> for no upload.
    /// </summary>
    public string? UploadFile { get; init; }

    /// <summary>
    /// Gets the name of the form part that holds <see cref="UploadFile"/>.
    /// </summary>
    /// <remarks>
    /// Defaults to file.
    /// </remarks>
    public string? UploadField { get; init; }

    /// <summary>
    /// Gets the audio source that the operation connects to a DJ port of the server instead of calling the API, or <see langword="null"/> for a call of the API.
    /// </summary>
    /// <remarks>
    /// The call is a PUT of the file to the DJ port on the host of the base URL, with the log-in of a streamer, as a streaming program sends it.
    /// </remarks>
    public RecorderSource? Source { get; init; }

    /// <summary>
    /// Gets the values to take from the answer for later operations, by name.
    /// </summary>
    /// <remarks>
    /// Each value is the place in the answer in the form that <see cref="CaptureLanguage.FindValue"/> reads, such as 0.id.
    /// </remarks>
    public IReadOnlyDictionary<string, string>? Capture { get; init; }

    /// <summary>
    /// Gets the fixed value that a captured name has in the fixtures, by name.
    /// </summary>
    /// <remarks>
    /// Each name must also be in <see cref="Capture"/>.
    /// A path that names the value in braces shows the fixed value in the fixture.
    /// </remarks>
    public IReadOnlyDictionary<string, string>? Canonical { get; init; }

    /// <summary>
    /// Gets the names whose real values in the answer are replaced by their fixed values, each with the places that hold it.
    /// </summary>
    /// <remarks>
    /// Each name needs a fixed value from an earlier operation.
    /// The body and the kept headers of the fixture show the fixed values, so that a recording on any server gives the same IDs.
    /// A place is one of the contexts that <see cref="CanonicalIds.Rewrite"/> reads, such as id, station or [key].
    /// </remarks>
    public IReadOnlyDictionary<string, IReadOnlyList<string>>? Rewrite { get; init; }

    /// <summary>
    /// Gets a value indicating whether the call only prepares or cleans up the server, so that it is sent and captured but writes no fixture.
    /// </summary>
    public bool Setup { get; init; }

    /// <summary>
    /// Gets the seconds to wait before the call is sent, for what the server finishes in the background.
    /// </summary>
    /// <remarks>
    /// Defaults to 0.
    /// </remarks>
    public int DelaySeconds { get; init; }

    /// <summary>
    /// Gets the condition that the answer must show, as a place and the value after an equals sign such as 0.sent_to_autodj=true, or <see langword="null"/> to take the first answer.
    /// </summary>
    /// <remarks>
    /// The call is sent again every half second until the answer shows the value or 30 seconds have passed, for what the server does in the background at a time that it does not give.
    /// The place follows the rules of <see cref="Capture"/>.
    /// </remarks>
    public string? WaitFor { get; init; }
}
