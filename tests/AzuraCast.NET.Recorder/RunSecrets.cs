using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// The passwords of the accounts that a run creates, made new for every run so that none is written into the repository.
/// </summary>
internal static class RunSecrets
{
    /// <summary>
    /// The name in braces for the password of the user that the list creates, its web login and its change of password.
    /// </summary>
    internal const string UserPassword = "userPassword";

    /// <summary>
    /// The name in braces for the password of the streamer that the list creates.
    /// </summary>
    internal const string StreamerPassword = "streamerPassword";

    /// <summary>
    /// The number of characters of a password.
    /// </summary>
    internal const int PasswordLength = 32;
    private const string Alphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <summary>
    /// Creates a new password for every name of the run.
    /// </summary>
    /// <returns>The passwords by their names.</returns>
    public static IReadOnlyDictionary<string, string> Create()
        => new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [UserPassword] = CreatePassword(),
            [StreamerPassword] = CreatePassword()
        };

    private static string CreatePassword()
        => RandomNumberGenerator.GetString(Alphabet, PasswordLength);
}
