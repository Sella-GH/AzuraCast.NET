using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Looks for what a fixture must not hold: a key, an installation UUID, the token of a log-in link, a password or a password hash, an address outside the documentation ranges, an e-mail address of a real domain or a URL of a host that is no placeholder or public service.
/// A finding names the rule and never the value, so a leak does not reach the test output.
/// The patterns of an e-mail address, a URL and a credential start at the <c language="text">@</c>, the colon and the end of the name, because a pattern that starts at every letter or quotation mark takes many times as long on a fixture of several megabytes.
/// </summary>
internal static partial class FixtureLeakScanner
{
    /// <summary>
    /// Public hosts that responses of AzuraCast carry on purpose. Add only public service hosts.
    /// The hosts so far are the demo site of AzuraCast, the link of the podcast that a fresh installation with the fixtures holds, its website, whose logo the URI of a two-factor registration names, the directory of Let's Encrypt, which the certificate log names, iana.org and localhost, which the log of the webhook test names, and totp, the type that this URI puts where a host would be. The avatar service is off on the recording server.
    /// </summary>
    private static readonly HashSet<string> PublicHosts = [with(StringComparer.OrdinalIgnoreCase), "demo.azuracast.com", "donate.azuracast.com", "www.azuracast.com", "acme-v02.api.letsencrypt.org", "iana.org", "localhost", "totp"];

    public static IReadOnlyList<string> Scan(RecordedFixture fixture)
    {
        ArgumentNullException.ThrowIfNull(fixture);

        List<string> findings = [];
        List<string> texts = [fixture.Path, fixture.ContentType ?? string.Empty];
        foreach (KeyValuePair<string, string> header in fixture.Headers)
        {
            texts.Add(header.Key);
            texts.Add(header.Value);
        }

        if (fixture.Body is not null)
            texts.Add(fixture.Body);

        foreach (string text in texts)
        {
            ScanText(text, findings);
        }

        return findings;
    }

    [GeneratedRegex(@"[0-9a-fA-F]{16}:[0-9a-fA-F]{32}", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex KeyPattern { get; }

    [GeneratedRegex(@"(?!00000000-0000-4000-8000-)[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex UuidPattern { get; }

    [GeneratedRegex(@"login-as(?:\\?/)[0-9]+(?:\\?/)(?!<token>)[A-Za-z0-9_\-]", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex LoginTokenPattern { get; }

    [GeneratedRegex(@"\$argon2(?:id|i|d)\$|" + ResponseAnonymiser.CredentialNameEndPattern + @"(?<quote>\\?"")(?<=\k<quote>" + ResponseAnonymiser.CredentialNamePattern + @"\k<quote>)\s*:\s*\k<quote>(?!<password>|\k<quote>)|\bpassword = \{str_[a-z]+\|(?!<password>|\(PASSWORD\))", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex PasswordPattern { get; }

    [GeneratedRegex(@"""(?:from|to)""\s*:\s*""\\""" + ResponseAnonymiser.AuditCredentialPattern + @"(?!<password>|\\"")", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex AuditPasswordPattern { get; }

    [GeneratedRegex(@"(?<=[\p{L}\p{M}\p{N}._%+\-])@(?<domain>(?:\\+u[0-9a-fA-F]{4}|[\p{L}\p{M}\p{N}\-])+(?:\.(?:\\+u[0-9a-fA-F]{4}|[\p{L}\p{M}\p{N}\-])+)+)", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex EmailPattern { get; }

    [GeneratedRegex(@"(?<=[A-Za-z0-9+.\-]):(?:\\?/){2}(?:[^/\\""'\s<>@]*@)?(?<host>\[[0-9A-Fa-f:.]+\]|[^/\\:?#""'\s<>]+)", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex UrlHostPattern { get; }

    private static void ScanText(string text, List<string> findings)
    {
        if (KeyPattern.IsMatch(text))
            findings.Add("a string of the shape of an API key");

        if (UuidPattern.IsMatch(text))
            findings.Add("a UUID that identifies an installation");

        if (LoginTokenPattern.IsMatch(text))
            findings.Add("the token of a log-in link");

        if (PasswordPattern.IsMatch(text) || AuditPasswordPattern.IsMatch(text))
            findings.Add("a password or a password hash");

        findings.AddRange(DocumentationRanges.Ipv4Pattern.Matches(text).Where(static match => IPAddress.TryParse(match.Value, out IPAddress? address) && !IsAllowedAddress(address)).Select(static _ => "an IPv4 address outside the documentation ranges"));
        findings.AddRange(DocumentationRanges.Ipv6Pattern.Matches(text).Where(static match => IPAddress.TryParse(match.Value, out IPAddress? address) && !IsAllowedAddress(address)).Select(static _ => "an IPv6 address outside the documentation range"));
        findings.AddRange(EmailPattern.Matches(text).Where(static match => !DocumentationRanges.IsDocumentationDomain(match.Groups["domain"].Value)).Select(static _ => "an e-mail address of a domain other than example.com, example.org and example.net"));
        findings.AddRange(UrlHostPattern.Matches(text).Where(static match => !IsAllowedHost(match.Groups["host"].Value)).Select(static _ => "a URL with a host that is neither a placeholder nor an allowed public host"));
    }

    private static bool IsAllowedAddress(IPAddress address)
        => IPAddress.Any.Equals(address) || IPAddress.IPv6Any.Equals(address) || DocumentationRanges.IsDocumentationAddress(address);

    private static bool IsAllowedHost(string host)
    {
        return (IPAddress.TryParse(host.Trim('[', ']'), out IPAddress? address))
            ? IsAllowedAddress(address)
            : (host.Equals(ResponseAnonymiser.Host, StringComparison.OrdinalIgnoreCase)
                || host.EndsWith(".example", StringComparison.OrdinalIgnoreCase)
                || DocumentationRanges.IsDocumentationDomain(LastTwoLabels(host))
                || PublicHosts.Contains(host));
    }

    private static ReadOnlySpan<char> LastTwoLabels(string host)
    {
        ReadOnlySpan<char> name = host;
        int lastDot = name.LastIndexOf('.');
        int start = (lastDot is > 0) ? name[..lastDot].LastIndexOf('.') + 1 : 0;
        return name[start..];
    }
}
