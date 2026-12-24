namespace AzuraCast.NET.Recorder;

/// <summary>
/// A DJ that streams a file to the DJ port of a station, so that the server records a broadcast of the streamer.
/// </summary>
internal sealed class RecorderSource
{
    /// <summary>
    /// Gets the DJ port, or a name in braces, such as {djPort}, for the value that an earlier operation captured.
    /// </summary>
    public required string Port { get; init; }

    /// <summary>
    /// Gets the user name of the streamer.
    /// </summary>
    public required string Username { get; init; }

    /// <summary>
    /// Gets the password of the streamer, usually a name in braces for a password of the run.
    /// </summary>
    public required string Password { get; init; }

    /// <summary>
    /// Gets the audio file, relative to the operations list.
    /// </summary>
    public required string File { get; init; }

    /// <summary>
    /// Gets the seconds after the start of the call at which the connection closes, which ends the session like a DJ that stops the program.
    /// </summary>
    /// <remarks>
    /// Defaults to 5.
    /// </remarks>
    public int Seconds { get; init; } = 5;
}
