using System;
using System.Globalization;

namespace AzuraCast.Api.Http;

/// <summary>
/// The one rule that decides whether an address lies on the origin of a connection.
/// </summary>
/// <remarks>
/// The key handler, the cookie handler and the redirect following of the sender all ask it, so neither a key nor a cookie goes to an address that a redirect may not reach, and the other way round.
/// </remarks>
internal static class AzuraCastOrigin
{
    /// <summary>
    /// Tells whether an address has the scheme, the host and the port of the connection's base address.
    /// </summary>
    /// <param name="connectionBase">The base address of the connection.</param>
    /// <param name="target">The address to check.</param>
    /// <returns><see langword="true"/> when <paramref name="target"/> is absolute and has the scheme, the host (compared in its IDN form, so a Unicode and a punycode spelling are one host) and the port of <paramref name="connectionBase"/>.</returns>
    public static bool IsSame(Uri connectionBase, Uri? target)
    {
        ArgumentNullException.ThrowIfNull(connectionBase);

        return target is { IsAbsoluteUri: true }
            && string.Equals(connectionBase.Scheme, target.Scheme, StringComparison.OrdinalIgnoreCase)
            && string.Equals(connectionBase.IdnHost, target.IdnHost, StringComparison.OrdinalIgnoreCase)
            && connectionBase.Port == target.Port;
    }

    /// <summary>
    /// Gets the text that two addresses have in common exactly when <see cref="IsSame"/> holds for them.
    /// </summary>
    /// <param name="address">An absolute address.</param>
    /// <returns>The scheme, the host in its IDN form and the port, such as <c language="text">https://example.org:443</c>.</returns>
    public static string GetKey(Uri address)
    {
        ArgumentNullException.ThrowIfNull(address);

        return string.Create(CultureInfo.InvariantCulture, $"{address.Scheme}://{address.IdnHost}:{address.Port}");
    }
}
