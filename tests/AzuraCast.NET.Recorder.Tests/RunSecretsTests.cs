using System;
using System.Collections.Generic;
using System.Linq;

using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The passwords that a run of the recorder creates.
/// </summary>
public sealed class RunSecretsTests
{
    [Fact]
    public void EveryRunGetsNewPasswordsOfTheSameLengthFromLettersAndDigits()
    {
        IReadOnlyDictionary<string, string> first = RunSecrets.Create();
        IReadOnlyDictionary<string, string> second = RunSecrets.Create();

        Assert.Equal([RunSecrets.StreamerPassword, RunSecrets.UserPassword], first.Keys.Order(StringComparer.Ordinal), StringComparer.Ordinal);
        Assert.All(first.Values.Concat(second.Values), static password =>
        {
            Assert.Equal(RunSecrets.PasswordLength, password.Length);
            Assert.All(password, static character => Assert.True(char.IsAsciiLetterOrDigit(character)));
        });
        Assert.NotEqual(first[RunSecrets.UserPassword], first[RunSecrets.StreamerPassword], StringComparer.Ordinal);
        Assert.NotEqual(first[RunSecrets.UserPassword], second[RunSecrets.UserPassword], StringComparer.Ordinal);
        Assert.NotEqual(first[RunSecrets.StreamerPassword], second[RunSecrets.StreamerPassword], StringComparer.Ordinal);
    }
}
