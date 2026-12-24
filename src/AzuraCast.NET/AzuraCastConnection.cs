using System;
using System.Text;

namespace AzuraCast.Api;

/// <summary>
/// The address and the API key of one AzuraCast installation, as an immutable value.
/// </summary>
/// <remarks>
/// <see cref="ToString"/> and the text of the record never show the key.
/// A connection without a key sends no key header.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html">Connect to an AzuraCast installation</seealso>
public sealed record class AzuraCastConnection
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AzuraCastConnection"/> class.
    /// </summary>
    /// <param name="baseAddress">The address of the installation, such as <c language="text">https://radio.example/</c> or <c language="text">https://radio.example/azuracast</c> for an install below a path, and a missing trailing slash is added.</param>
    /// <param name="apiKey">The API key, or <see langword="null"/> to call without one.</param>
    /// <param name="allowInsecureHttp">Whether an <c language="text">http://</c> address is allowed, which sends the key in clear text.</param>
    /// <exception cref="System.ArgumentNullException"><paramref name="baseAddress"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException">The address is not an absolute <c language="text">http://</c> or <c language="text">https://</c> address without user information, query, fragment or IPv6 zone ID, it is <c language="text">http://</c> while <paramref name="allowInsecureHttp"/> is <see langword="false"/>, or the key is empty or holds a character that a header cannot carry.</exception>
    public AzuraCastConnection(Uri baseAddress, string? apiKey = null, bool allowInsecureHttp = false)
    {
        ArgumentNullException.ThrowIfNull(baseAddress);

        BaseAddress = Normalise(baseAddress, allowInsecureHttp);
        ApiKey = ValidateKey(apiKey);
        AllowInsecureHttp = allowInsecureHttp;
    }

    /// <summary>
    /// Gets the address of the installation, normalised to end with a slash.
    /// </summary>
    public Uri BaseAddress { get; }

    /// <summary>
    /// Gets the API key, or <see langword="null"/> when the connection has none.
    /// </summary>
    public string? ApiKey { get; }

    /// <summary>
    /// Gets a value that tells whether an <c language="text">http://</c> address is allowed.
    /// </summary>
    public bool AllowInsecureHttp { get; }

    /// <summary>
    /// The path segment that the address of every endpoint of the API starts with.
    /// </summary>
    internal const string ApiSegment = "api";

    /// <summary>
    /// Throws when an address is not an absolute <c language="text">http://</c> or <c language="text">https://</c> address without user information, query, fragment or IPv6 zone ID.
    /// </summary>
    /// <param name="baseAddress">The address to check.</param>
    /// <param name="parameterName">The name that the exception carries.</param>
    /// <exception cref="System.ArgumentException">The address is one that a connection rejects whatever <see cref="AllowInsecureHttp"/> is.</exception>
    internal static void ThrowIfInvalidAddress(Uri baseAddress, string parameterName)
    {
        if (!baseAddress.IsAbsoluteUri)
            throw new ArgumentException("The base address must be an absolute address.", parameterName);

        if (!(IsHttp(baseAddress) || string.Equals(baseAddress.Scheme, Uri.UriSchemeHttps, StringComparison.Ordinal)))
            throw new ArgumentException("The base address must be an http or https address.", parameterName);

        if (baseAddress.UserInfo.Length is not 0 || baseAddress.Query.Length is not 0 || baseAddress.Fragment.Length is not 0)
            throw new ArgumentException("The base address must have no user information, query or fragment.", parameterName);

        ThrowIfZoneId(baseAddress, parameterName);
    }

    /// <summary>
    /// Throws when an address carries an IPv6 zone ID, such as the <c language="text">%25eth0</c> of <c language="text">http://[fe80::1%25eth0]/</c>.
    /// </summary>
    /// <param name="baseAddress">The absolute address to check.</param>
    /// <param name="parameterName">The name that the exception carries.</param>
    /// <exception cref="System.ArgumentException">The address carries a zone ID.</exception>
    /// <remarks>
    /// <see cref="System.Uri.AbsoluteUri"/> and <see cref="System.UriBuilder"/> drop the zone, and <see cref="System.Net.Http.HttpClient"/> reads <c language="text">%25eth0</c> as the zone <c language="text">25eth0</c>, so a request to such an address would miss its interface or lose its key.
    /// </remarks>
    internal static void ThrowIfZoneId(Uri baseAddress, string parameterName)
    {
        if (baseAddress.HostNameType is not UriHostNameType.IPv6)
            return;

        string host = baseAddress.DnsSafeHost;
        int zone = host.IndexOf('%', StringComparison.Ordinal);
        if (zone is >= 0)
            throw new ArgumentException($"The base address must have no IPv6 zone ID ({host[zone..]}): give the address without it, or a host name.", parameterName);
    }

    /// <summary>
    /// Throws when a key is empty, white space or holds a character that a header cannot carry, with no message that holds the key.
    /// </summary>
    /// <param name="apiKey">The key to check.</param>
    /// <param name="parameterName">The name that the exception carries.</param>
    /// <exception cref="System.ArgumentException">The key is one that a connection rejects.</exception>
    internal static void ThrowIfInvalidKey(string apiKey, string parameterName)
    {
#pragma warning disable S3236 // The caller names the option, because the expression of the argument would only say apiKey (2026-12-13).
        ArgumentException.ThrowIfNullOrWhiteSpace(apiKey, parameterName);
#pragma warning restore S3236

        if (apiKey.AsSpan().IndexOfAnyExceptInRange('!', '~') is >= 0)
            throw new ArgumentException("The API key holds a character that a header cannot carry.", parameterName);
    }

    private static bool IsHttp(Uri baseAddress)
        => string.Equals(baseAddress.Scheme, Uri.UriSchemeHttp, StringComparison.Ordinal);

    private static Uri Normalise(Uri baseAddress, bool allowInsecureHttp)
    {
        ThrowIfInvalidAddress(baseAddress, nameof(baseAddress));

        if (IsHttp(baseAddress) && !allowInsecureHttp)
            throw new ArgumentException("An http base address needs AllowInsecureHttp, because it sends the API key in clear text.", nameof(baseAddress));

        if (baseAddress.AbsolutePath is [.., '/'])
            return baseAddress;

        UriBuilder builder = new(baseAddress) { Path = $"{baseAddress.AbsolutePath}/" };
        return builder.Uri;
    }

    private static string? ValidateKey(string? apiKey)
    {
        if (apiKey is null)
            return null;

        ThrowIfInvalidKey(apiKey, nameof(apiKey));
        return apiKey;
    }

    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(nameof(BaseAddress)).Append(" = ").Append(BaseAddress);
        string keyState = (ApiKey is null) ? "none" : "hidden";

        builder.Append(", ").Append(nameof(ApiKey)).Append(" = ").Append(keyState);
        builder.Append(", ").Append(nameof(AllowInsecureHttp)).Append(" = ").Append(AllowInsecureHttp);
        return true;
    }
}
