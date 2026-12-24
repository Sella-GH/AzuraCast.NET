using System;
using System.Net.Http.Headers;

namespace AzuraCast.Api.Http;

/// <summary>
/// The one cookie that a call reads from its answer, because the library keeps no cookies.
/// </summary>
/// <param name="name">The name of the cookie.</param>
/// <remarks>
/// <see cref="System.Net.CookieContainer"/> reads the header too, but it drops a cookie that the clock of the client takes for expired, and only the server decides how long its session lives.
/// </remarks>
internal sealed class AzuraCastAnswerCookie(string name)
{
    internal const string HeaderName = "Set-Cookie";

    /// <summary>
    /// Gets the name of the cookie.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Gets the value that <see cref="TryRead"/> found, or an empty text before.
    /// </summary>
    public string Value { get; private set; } = string.Empty;

    /// <summary>
    /// Reads the value of the cookie from the headers of an answer, where the last cookie of the name counts.
    /// </summary>
    /// <param name="headers">The headers of the answer.</param>
    /// <returns><see langword="true"/> when the answer sets the cookie to a value that a request can send back.</returns>
    public bool TryRead(HttpResponseHeaders headers)
    {
        ArgumentNullException.ThrowIfNull(headers);

        Value = string.Empty;
        if (headers.NonValidated.TryGetValues(HeaderName, out HeaderStringValues cookies))
        {
            foreach (string cookie in cookies)
            {
                ReadValue(cookie);
            }
        }

        return AzuraCastCookieArgument.IsValue(Value);
    }

    private void ReadValue(ReadOnlySpan<char> cookie)
    {
        int attributes = cookie.IndexOf(';');
        ReadOnlySpan<char> pair = (attributes is < 0) ? cookie : cookie[..attributes];
        int separator = pair.IndexOf('=');
        if (separator is >= 0 && pair[..separator].Trim().SequenceEqual(Name))
            Value = pair[(separator + 1)..].Trim().ToString();
    }
}
