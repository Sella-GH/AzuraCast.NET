using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// A logged-in web session of one user, which AzuraCast needs to create the first API key of that user.
/// </summary>
internal sealed partial class WebSession : IDisposable
{
    internal const string CsrfHeader = "X-API-CSRF";

    private readonly SocketsHttpHandler _handler;

    private WebSession(SocketsHttpHandler handler, HttpClient client, string csrfToken)
    {
        _handler = handler;
        Client = client;
        CsrfToken = csrfToken;
    }

    /// <summary>
    /// Gets the client that holds the session cookie.
    /// </summary>
    public HttpClient Client { get; }

    /// <summary>
    /// Gets the token that an API call of the session sends in <see cref="CsrfHeader"/>.
    /// </summary>
    public string CsrfToken { get; }

    /// <summary>
    /// Logs in with the form of the web interface and reads the token for the API calls of the session.
    /// </summary>
    /// <param name="baseUrl">The base URL of the server.</param>
    /// <param name="username">The e-mail address of the user.</param>
    /// <param name="password">The password of the user.</param>
    /// <param name="cancellationToken">A token to cancel the login.</param>
    /// <returns>The session, or <see langword="null"/> when the login or the token failed.</returns>
    public static async Task<WebSession?> OpenAsync(Uri baseUrl, string username, string password, CancellationToken cancellationToken)
    {
        SocketsHttpHandler handler = new() { AllowAutoRedirect = false, CookieContainer = new CookieContainer() };
        HttpClient client = new(handler, disposeHandler: false) { BaseAddress = baseUrl, Timeout = TimeSpan.FromSeconds(30) };
        try
        {
            using FormUrlEncodedContent form = new([KeyValuePair.Create("username", username), KeyValuePair.Create("password", password)]);
            using HttpResponseMessage login = await client.PostAsync(new Uri("/login", UriKind.Relative), form, cancellationToken);
            if (login.StatusCode is not HttpStatusCode.Redirect)
                return Fail(handler, client);

            // A wrong password is a redirect as well, and only the profile page tells the two apart.
            using HttpResponseMessage page = await client.GetAsync(new Uri("/profile", UriKind.Relative), cancellationToken);
            if (page.StatusCode is not HttpStatusCode.OK)
                return Fail(handler, client);

            string profile = await page.Content.ReadAsStringAsync(cancellationToken);
            return (CsrfPattern.Match(profile) is { Success: true } match)
                ? new WebSession(handler, client, match.Groups["token"].Value)
                : Fail(handler, client);
        }
        catch
        {
            client.Dispose();
            handler.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Releases the client and the handler, which ends the session.
    /// </summary>
    public void Dispose()
    {
        Client.Dispose();
        _handler.Dispose();
    }

    [GeneratedRegex(@"apiCsrf""\s*:\s*""(?<token>[^""]+)""", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CsrfPattern { get; }

    private static WebSession? Fail(SocketsHttpHandler handler, HttpClient client)
    {
        client.Dispose();
        handler.Dispose();
        return null;
    }
}
