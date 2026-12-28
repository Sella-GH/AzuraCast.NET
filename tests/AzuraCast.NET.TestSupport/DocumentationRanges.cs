using System;
using System.Net;
using System.Text.RegularExpressions;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// What counts as a placeholder in a fixture: the addresses that RFC 5737 and RFC 3849 reserve for documentation and the domains that RFC 2606 reserves for examples, and the patterns that find an address in a text.
/// The <see cref="ResponseAnonymiser"/> and the scan of the committed fixtures both decide with these which address and which domain is a placeholder, so the two cannot disagree on it.
/// </summary>
public static partial class DocumentationRanges
{
    /// <summary>
    /// The match timeout of every pattern of the testing helpers and of the leak scan, because a pattern without one can hang on hostile input.
    /// It is wall-clock time, so it leaves room for a fixture of several megabytes on a computer under load.
    /// </summary>
    public const int TimeoutMilliseconds = 10_000;

    /// <summary>
    /// Gets the pattern of an IPv4 address in a text.
    /// </summary>
    [GeneratedRegex(@"(?<![0-9.])(?:[0-9]{1,3}\.){3}[0-9]{1,3}(?![0-9]|\.[0-9])", RegexOptions.None, matchTimeoutMilliseconds: TimeoutMilliseconds)]
    public static partial Regex Ipv4Pattern { get; }

    /// <summary>
    /// Gets the pattern of an IPv6 address in a text. An IPv4 address at the end, as in <c language="text">::ffff:192.0.2.1</c>, belongs to it, and <see cref="Ipv4Pattern"/> finds that one as well.
    /// </summary>
    [GeneratedRegex(@"(?<![0-9A-Fa-f:])(?:[0-9A-Fa-f]{0,4}:){2,7}(?:(?:[0-9]{1,3}\.){3}[0-9]{1,3}|[0-9A-Fa-f]{0,4})(?![0-9A-Fa-f:]|\.[0-9])", RegexOptions.None, matchTimeoutMilliseconds: TimeoutMilliseconds)]
    public static partial Regex Ipv6Pattern { get; }

    /// <summary>
    /// Tells whether an address lies in a range that is reserved for documentation: 192.0.2.0/24, 198.51.100.0/24, 203.0.113.0/24 or 2001:db8::/32. An IPv4-mapped IPv6 address counts by its IPv4 address.
    /// </summary>
    /// <param name="address">The address to test.</param>
    /// <returns><see langword="true"/> for an address of a documentation range.</returns>
    public static bool IsDocumentationAddress(IPAddress address)
    {
        ArgumentNullException.ThrowIfNull(address);

        IPAddress counted = (address.IsIPv4MappedToIPv6) ? address.MapToIPv4() : address;
        Span<byte> bytes = stackalloc byte[16];
        bool hasBytes = counted.TryWriteBytes(bytes, out int written);
        bool isDocumentation = (written is 4)
            ? (bytes[..3].SequenceEqual<byte>([192, 0, 2]) || bytes[..3].SequenceEqual<byte>([198, 51, 100]) || bytes[..3].SequenceEqual<byte>([203, 0, 113]))
            : bytes[..4].SequenceEqual<byte>([0x20, 0x01, 0x0d, 0xb8]);

        return hasBytes && isDocumentation;
    }

    /// <summary>
    /// Tells whether a domain is one of the three that are reserved for examples.
    /// </summary>
    /// <param name="domain">The domain without a user name or a scheme, such as example.com.</param>
    /// <returns><see langword="true"/> for example.com, example.org and example.net.</returns>
    public static bool IsDocumentationDomain(ReadOnlySpan<char> domain)
        => domain.Equals("example.com", StringComparison.OrdinalIgnoreCase)
            || domain.Equals("example.org", StringComparison.OrdinalIgnoreCase)
            || domain.Equals("example.net", StringComparison.OrdinalIgnoreCase);
}
