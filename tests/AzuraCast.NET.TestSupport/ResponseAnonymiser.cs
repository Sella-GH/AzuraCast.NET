using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// Replaces everything a response could use to identify a server or a person with a fixed placeholder, as the security rules of the repository ask.
/// </summary>
public static partial class ResponseAnonymiser
{
    /// <summary>
    /// The host of every server URL in a fixture.
    /// </summary>
    public const string Host = "azuracast.example";

    /// <summary>
    /// The placeholder for an API key.
    /// </summary>
    public const string ApiKeyPlaceholder = "<api key>";

    /// <summary>
    /// The rule that replaces the origin of the server.
    /// </summary>
    public const string OriginRule = "origin";

    /// <summary>
    /// The rule that replaces API keys.
    /// </summary>
    public const string ApiKeyRule = "api-key";

    /// <summary>
    /// The rule that replaces e-mail addresses.
    /// </summary>
    public const string EmailRule = "email";

    /// <summary>
    /// The rule that replaces the literal names collected from the server.
    /// </summary>
    public const string NameRule = "name";

    /// <summary>
    /// The rule that replaces IPv4 addresses.
    /// </summary>
    public const string Ipv4Rule = "ipv4";

    /// <summary>
    /// The rule that replaces IPv6 addresses.
    /// </summary>
    public const string Ipv6Rule = "ipv6";

    /// <summary>
    /// The rule that replaces UUIDs, such as the unique identifier of an installation.
    /// </summary>
    public const string UuidRule = "uuid";

    /// <summary>
    /// The rule that replaces the token of a log-in link.
    /// </summary>
    public const string TokenRule = "token";

    /// <summary>
    /// The rule that replaces the secret of a two-factor registration.
    /// </summary>
    public const string SecretRule = "secret";

    /// <summary>
    /// The rule that replaces the passwords of a station, such as the source password of its frontend.
    /// </summary>
    public const string PasswordRule = "password";

    /// <summary>
    /// The rule that replaces the avatar service of an account, whose address holds a public host and a hash of the e-mail address.
    /// </summary>
    public const string AvatarRule = "avatar";

    /// <summary>
    /// The rule that replaces the upload time in the file name of an uploaded asset, such as the default album art, which differs on every server.
    /// </summary>
    public const string AssetTimeRule = "asset-time";

    /// <summary>
    /// The upload time that replaces the upload time in the file name of an uploaded asset, of the art of a streamer, a podcast or an episode and of the art and the waveform of a file.
    /// </summary>
    public const string AssetTime = "1797523855";

    /// <summary>
    /// The hash that replaces the hash of the e-mail address in an avatar address, because the hash names the address.
    /// </summary>
    public const string AvatarHash = "00000000000000000000000000000000";

    /// <summary>
    /// The placeholder for the identifier of an API key.
    /// </summary>
    public const string ApiKeyIdPlaceholder = "<api key id>";

    /// <summary>
    /// The placeholder for the token of a log-in link.
    /// </summary>
    public const string TokenPlaceholder = "<token>";

    /// <summary>
    /// The placeholder for the secret of a two-factor registration.
    /// </summary>
    public const string SecretPlaceholder = "<secret>";

    /// <summary>
    /// The placeholder for a password.
    /// </summary>
    public const string PasswordPlaceholder = "<password>";

    /// <summary>
    /// The pattern of the end of every name that <see cref="CredentialNamePattern"/> matches. It is rare in a response, so a search that starts with it is fast.
    /// </summary>
    public const string CredentialNameEndPattern = "(?:" + CredentialSuffixes + "|" + CredentialNames + ")";

    /// <summary>
    /// The pattern of the name of a JSON property that holds a password or another credential, such as <c language="text">source_pw</c>, <c language="text">mail_smtp_password</c>, <c language="text">s3CredentialSecret</c> and the <c language="text">apikey</c> of a webhook.
    /// </summary>
    public const string CredentialNamePattern = "(?:[A-Za-z0-9_]*(?:" + CredentialSuffixes + ")|" + CredentialNames + ")";

    /// <summary>
    /// The pattern of the place before a credential in a change of the audit log, which names the property in <c language="text">field</c> and holds both values as JSON texts in <c language="text">from</c> and <c language="text">to</c>.
    /// </summary>
    public const string AuditCredentialPattern = @"(?<=""field""\s*:\s*""" + CredentialNamePattern + @"""\s*,(?:\s*""from""\s*:\s*""(?:[^""\\]|\\.)*""\s*,)?\s*""(?:from|to)""\s*:\s*""\\"")";
    private const string CredentialSuffixes = "_pw|[Pp]assword|_secret|Secret|_token|Token|_api_key|_license_key|PrivateKey|PassPhrase|CredentialKey|AppKey";
    private const string CredentialNames = "token|apikey|partner_key";

    /// <summary>
    /// Anonymises one text, such as a response body or a header value.
    /// </summary>
    /// <param name="text">The text to anonymise.</param>
    /// <param name="context">What the recorder knows about the server.</param>
    /// <returns>The anonymised text and the number of replacements per rule.</returns>
    public static AnonymisationResult Anonymise(string text, AnonymisationContext context)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(context);

        Dictionary<string, int> counts = [with(StringComparer.Ordinal)];
        string result = text;

        // The recorder's own key first, then anything of the shape of a key.
        if (!string.IsNullOrEmpty(context.ApiKey))
            result = ReplaceLiteral(result, context.ApiKey, ApiKeyPlaceholder, ApiKeyRule, counts);

        int separator = context.ApiKey?.IndexOf(':', StringComparison.Ordinal) ?? -1;
        if (separator is >= 8)
            result = ReplaceLiteral(result, context.ApiKey![..separator], ApiKeyIdPlaceholder, ApiKeyRule, counts);

        result = ApiKeyPattern.Replace(result, _ =>
        {
            Count(counts, ApiKeyRule);
            return ApiKeyPlaceholder;
        });

        result = TokenPattern.Replace(result, match =>
        {
            Count(counts, TokenRule);
            return match.Groups["prefix"].Value + TokenPlaceholder;
        });

        result = ReplacePasswords(result, counts);

        result = SecretPattern.Replace(result, match =>
        {
            Count(counts, SecretRule);
            return match.Groups["prefix"].Value + SecretPlaceholder;
        });

        result = AvatarPattern.Replace(result, match =>
        {
            Count(counts, AvatarRule);
            if (!match.Groups["hash"].Success)
                return "https://avatar.example";

            string size = (match.Groups["size"].Success) ? $"?size={match.Groups["size"].Value}" : string.Empty;
            return $"https://avatar.example/avatar/{AvatarHash}{size}";
        });

        // The longest first, so an origin that starts like another one is replaced whole.
        foreach (Uri origin in context.AdditionalOrigins.Append(context.BaseUrl).OrderByDescending(static origin => origin.Authority.Length))
        {
            result = ReplaceOrigin(result, origin, counts);
        }

        result = ReplaceAssetTimes(result, counts);
        result = ReplaceUuids(result, counts);
        result = ReplaceEmails(result, counts);
        result = ReplaceNames(result, context.KnownNames, counts);
        result = ReplaceIpv4(result, counts);
        result = ReplaceIpv6(result, counts);

        return new AnonymisationResult(result, counts);
    }

    private static string ReplaceAssetTimes(string text, Dictionary<string, int> counts)
        => AssetTimePattern.Replace(text, match =>
        {
            Count(counts, AssetTimeRule);
            return match.Groups["prefix"].Value + AssetTime + match.Groups["suffix"].Value;
        });

    [GeneratedRegex(@"(?<prefix>(?:\\?/)static(?:\\?/)uploads(?:\\?/)[a-z_]+\.|(?:\\?/)art-(?=[0-9]{5})|(?:\\?/)(?:art|waveform)(?:\\?/)[0-9a-f]{24}-(?=[0-9]{5}))[0-9]+(?<suffix>\.[a-z0-9]+)", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex AssetTimePattern { get; }

    [GeneratedRegex(@"[0-9a-f]{16}:[0-9a-f]{32}", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex ApiKeyPattern { get; }

    [GeneratedRegex(@"(?<prefix>login-as(?:\\?/)[0-9]+(?:\\?/))[A-Za-z0-9_\-]+", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex TokenPattern { get; }

    private static string ReplacePasswords(string text, Dictionary<string, int> counts)
    {
        string result = text;
        foreach (Regex pattern in new[] { PasswordPattern, NestedPasswordPattern, AuditPasswordPattern, LiquidsoapPasswordPattern, PasswordHashPattern })
        {
            result = pattern.Replace(result, match =>
            {
                Count(counts, PasswordRule);
                return match.Groups["prefix"].Value + PasswordPlaceholder;
            });
        }

        return result;
    }

    [GeneratedRegex(@"(?<prefix>""" + CredentialNamePattern + @"""\s*:\s*"")(?:[^""\\]|\\.)+(?="")", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex PasswordPattern { get; }

    [GeneratedRegex(AuditCredentialPattern + @"(?!<password>)(?:[^""\\]|\\\\(?:\\.|[^""\\])|\\[^""\\])+(?=\\"")", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex AuditPasswordPattern { get; }

    // A text can hold the JSON of a value, such as a whole object that the audit log names, whose quotation marks are escaped once and whose escapes are escaped twice.
    [GeneratedRegex(@"(?<prefix>\\""" + CredentialNamePattern + @"\\""\s*:\s*\\"")(?:[^""\\]|\\\\(?:\\.|[^""\\])|\\[^""\\])+(?=\\"")", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex NestedPasswordPattern { get; }

    [GeneratedRegex(@"\$argon2(?:id|i|d)\$v=[0-9]+\$m=[0-9]+,t=[0-9]+,p=[0-9]+\$(?:[A-Za-z0-9+]|\\*/)+\$(?:[A-Za-z0-9+]|\\*/)+", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex PasswordHashPattern { get; }

    [GeneratedRegex(@"(?<prefix>(?:settings\.azuracast\.api_key :=|\bpassword =) \{(?<tag>str_[a-z]+)\|)(?!\(PASSWORD\)\|)(?:(?!\|\k<tag>\}).)+(?=\|\k<tag>\})", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex LiquidsoapPasswordPattern { get; }

    [GeneratedRegex(@"(?<prefix>(?:""secret""\s*:\s*""|[?&]secret=))[A-Za-z0-9]+", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex SecretPattern { get; }

    [GeneratedRegex(@"https:(?:\\?/){2}(?:seccdn\.)?libravatar\.org(?:(?:\\?/)avatar(?:\\?/)(?<hash>[0-9a-f]+)(?:\?d=[^&""\s]*(?:&(?:amp;)?size=(?<size>[0-9]+))?)?)?", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex AvatarPattern { get; }

    [GeneratedRegex(@"[0-9A-Fa-f]{8}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{4}-[0-9A-Fa-f]{12}", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex UuidPattern { get; }

    [GeneratedRegex(@"(?:\\+u[0-9a-fA-F]{4}|[\p{L}\p{M}\p{N}._%+\-])+@(?:\\+u[0-9a-fA-F]{4}|[\p{L}\p{M}\p{N}\-])+(?:\.(?:\\+u[0-9a-fA-F]{4}|[\p{L}\p{M}\p{N}\-])+)+", RegexOptions.None, matchTimeoutMilliseconds: DocumentationRanges.TimeoutMilliseconds)]
    private static partial Regex EmailPattern { get; }

    private static readonly string[] Schemes = ["http", "https"];

    private static string ReplaceOrigin(string text, Uri baseUrl, Dictionary<string, int> counts)
    {
        string authority = baseUrl.Authority;
        string result = text;

        // Both the plain and the JSON-escaped form (http:\/\/host), with the scheme of the base URL and the other one.
        foreach (string scheme in Schemes)
        {
            result = ReplaceLiteral(result, scheme + "://" + authority, "https://" + Host, OriginRule, counts);
            result = ReplaceLiteral(result, scheme + """:\/\/""" + authority, """https:\/\/""" + Host, OriginRule, counts);
        }

        // A bare host name, as in a header or a message. An IP address is left to the address rules.
        return (baseUrl.HostNameType is UriHostNameType.Dns)
            ? ReplaceLiteral(result, baseUrl.Host, Host, OriginRule, counts)
            : result;
    }

    private static string ReplaceUuids(string text, Dictionary<string, int> counts)
    {
        Dictionary<string, string> known = [with(StringComparer.OrdinalIgnoreCase)];
        return UuidPattern.Replace(text, match =>
        {
            if (!known.TryGetValue(match.Value, out string? placeholder))
            {
                placeholder = string.Create(CultureInfo.InvariantCulture, $"00000000-0000-4000-8000-{known.Count + 1:D12}");
                known[match.Value] = placeholder;
            }

            Count(counts, UuidRule);
            return placeholder;
        });
    }

    private static string ReplaceEmails(string text, Dictionary<string, int> counts)
    {
        Dictionary<string, string> known = [with(StringComparer.OrdinalIgnoreCase)];
        return EmailPattern.Replace(text, match =>
        {
            ReadOnlySpan<char> address = match.Value;
            if (DocumentationRanges.IsDocumentationDomain(address[(address.LastIndexOf('@') + 1)..]))
                return match.Value;

            if (!known.TryGetValue(match.Value, out string? placeholder))
            {
                placeholder = string.Create(CultureInfo.InvariantCulture, $"user{known.Count + 1}@example.com");
                known[match.Value] = placeholder;
            }

            Count(counts, EmailRule);
            return placeholder;
        });
    }

    private static string ReplaceNames(string text, IReadOnlyDictionary<string, string> names, Dictionary<string, int> counts)
    {
        // The longest name first, so a name that contains another one is replaced whole.
        List<KeyValuePair<string, string>> ordered = [.. names];
        ordered.Sort(static (left, right) => right.Key.Length.CompareTo(left.Key.Length));

        string result = text;
        foreach (KeyValuePair<string, string> name in ordered.Where(static name => name.Key.Length is > 0))
        {
            foreach (string spelling in GetSpellings(name.Key))
            {
                result = ReplaceLiteral(result, spelling, name.Value, NameRule, counts);
            }
        }

        return result;
    }

    /// <summary>
    /// Gives a name as AzuraCast writes it: as it is, with the escapes of an answer, with the escapes of a webhook body, which also cover a slash and every character beyond ASCII, and as a JSON text inside the text of an answer, which the audit log holds.
    /// </summary>
    private static IEnumerable<string> GetSpellings(string name)
    {
        string quoted = Quote(name);
        string ascii = EscapeBeyondAscii(quoted);

        return new[] { name, quoted, ascii.Replace("/", """\/""", StringComparison.Ordinal), Quote(ascii) }.Distinct(StringComparer.Ordinal);
    }

    private static string Quote(string text)
        => text.Replace("""\""", """\\""", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal);

    private static string EscapeBeyondAscii(string text)
    {
        StringBuilder escaped = new(text.Length);
        foreach (char character in text)
        {
            if (char.IsAscii(character))
            {
                escaped.Append(character);
            }
            else
            {
                escaped.Append(CultureInfo.InvariantCulture, $"""\u{Convert.ToInt32(character):x4}""");
            }
        }

        return escaped.ToString();
    }

    private static string ReplaceIpv4(string text, Dictionary<string, int> counts)
    {
        Dictionary<string, string> known = [with(StringComparer.Ordinal)];
        return DocumentationRanges.Ipv4Pattern.Replace(text, match =>
        {
            // A match that is not an address (an octet above 255) and the unspecified address stay.
            if (!IPAddress.TryParse(match.Value, out IPAddress? address) || address.AddressFamily is not AddressFamily.InterNetwork || IPAddress.Any.Equals(address) || DocumentationRanges.IsDocumentationAddress(address))
                return match.Value;

            if (!known.TryGetValue(match.Value, out string? placeholder))
            {
                // 192.0.2.0/24 is reserved for documentation (RFC 5737).
                placeholder = string.Create(CultureInfo.InvariantCulture, $"192.0.2.{(known.Count % 254) + 1}");
                known[match.Value] = placeholder;
            }

            Count(counts, Ipv4Rule);
            return placeholder;
        });
    }

    private static string ReplaceIpv6(string text, Dictionary<string, int> counts)
    {
        Dictionary<string, string> known = [with(StringComparer.OrdinalIgnoreCase)];
        return DocumentationRanges.Ipv6Pattern.Replace(text, match =>
        {
            if (!IPAddress.TryParse(match.Value, out IPAddress? address) || address.AddressFamily is not AddressFamily.InterNetworkV6 || IPAddress.IPv6Any.Equals(address) || DocumentationRanges.IsDocumentationAddress(address))
                return match.Value;

            if (!known.TryGetValue(match.Value, out string? placeholder))
            {
                // 2001:db8::/32 is reserved for documentation (RFC 3849).
                placeholder = string.Create(CultureInfo.InvariantCulture, $"2001:db8::{known.Count + 1}");
                known[match.Value] = placeholder;
            }

            Count(counts, Ipv6Rule);
            return placeholder;
        });
    }

    private static string ReplaceLiteral(string text, string value, string replacement, string rule, Dictionary<string, int> counts)
    {
        int index = text.IndexOf(value, StringComparison.OrdinalIgnoreCase);
        if (index is < 0)
            return text;

        StringBuilder builder = new(text.Length);
        int start = 0;
        while (index is >= 0)
        {
            builder.Append(text, start, index - start).Append(replacement);
            Count(counts, rule);
            start = index + value.Length;
            index = text.IndexOf(value, start, StringComparison.OrdinalIgnoreCase);
        }

        return builder.Append(text, start, text.Length - start).ToString();
    }

    private static void Count(Dictionary<string, int> counts, string rule)
        => counts[rule] = counts.GetValueOrDefault(rule) + 1;
}
