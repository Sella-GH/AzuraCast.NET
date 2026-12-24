using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Replaces the real host name of every URL and every e-mail address in a sample value of the document with <c language="text">example.com</c> (RFC 2606).
/// </summary>
internal static partial class ExampleHosts
{
    private const string Replacement = "example.com";

    /// <summary>
    /// Replaces the host of every URL and the domain of every e-mail address, except a host that is already reserved for examples or the local machine, and an IP address.
    /// </summary>
    public static string Anonymise(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        return HostExpression.Replace(text, static match => (IsReserved(match.Value)) ? match.Value : Replacement);
    }

    private static bool IsReserved(string host)
    {
        return string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase) ||
            host.All(static character => char.IsAsciiDigit(character) || character is '.') ||
            host.EndsWith(".example", StringComparison.OrdinalIgnoreCase) ||
            host.EndsWith(".invalid", StringComparison.OrdinalIgnoreCase) ||
            host.EndsWith(".test", StringComparison.OrdinalIgnoreCase) ||
            IsExampleDomain(host, "com") ||
            IsExampleDomain(host, "net") ||
            IsExampleDomain(host, "org");
    }

    private static bool IsExampleDomain(string host, string topLevel)
        => string.Equals(host, $"example.{topLevel}", StringComparison.OrdinalIgnoreCase) || host.EndsWith($".example.{topLevel}", StringComparison.OrdinalIgnoreCase);

    [GeneratedRegex(@"(?:(?<=://)|(?<=[\p{L}\p{M}\p{N}._%+-]@))[\p{L}\p{N}](?:[\p{L}\p{M}\p{N}._-]*[\p{L}\p{N}])?", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HostExpression { get; }
}
