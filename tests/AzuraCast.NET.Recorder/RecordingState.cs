using System;
using System.Collections.Generic;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// What a run of the recorder has captured so far, for the operations that follow.
/// </summary>
internal sealed class RecordingState
{
    private readonly Dictionary<string, string> _captured;
    private readonly Dictionary<string, string> _canonical = new(MovingValues.Fixed, StringComparer.Ordinal);

    public RecordingState(AnonymisationContext context, in DateTimeOffset now)
    {
        Context = context;
        IReadOnlyDictionary<string, string> passwords = RunSecrets.Create();
        _captured = new Dictionary<string, string>(passwords, StringComparer.Ordinal);
        Secrets = [.. passwords.Values];
        foreach (KeyValuePair<string, string> value in MovingValues.Create(in now))
        {
            _captured[value.Key] = value.Value;
        }
    }

    public AnonymisationContext Context { get; set; }
    public bool Stale { get; set; }

    /// <summary>
    /// Gets the captured values, which start with the passwords and the dates of the run so that the bodies and the login files can name them.
    /// </summary>
    public IReadOnlyDictionary<string, string> Captured
        => _captured;

    /// <summary>
    /// Gets the passwords of the run, which no fixture may hold.
    /// </summary>
    public IReadOnlyCollection<string> Secrets { get; }

    public IReadOnlyDictionary<string, string> Canonical
        => _canonical;

    /// <summary>
    /// Keeps a captured value, and the fixed value that stands for it in the fixtures when it has one.
    /// </summary>
    public void Capture(string name, string value, string? fixedValue)
    {
        _captured[name] = value;
        if (fixedValue is not null)
            _canonical[name] = fixedValue;
    }
}
