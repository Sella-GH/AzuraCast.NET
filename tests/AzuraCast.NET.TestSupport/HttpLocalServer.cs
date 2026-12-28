using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// A minimal HTTP/1.1 server on the loopback address with real sockets, for the tests that need the real primary handler of the library: redirects, decompression and connection reuse.
/// </summary>
/// <remarks>
/// The server answers through a function of the test, or through fixed answers per path that <see cref="Answer"/> sets.
/// </remarks>
internal sealed class HttpLocalServer : IDisposable
{
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly Func<HttpSeenRequest, HttpLocalResponse> _respond;
    private readonly string? _keyHeader;
    private readonly Dictionary<string, (int Status, string Body)> _routes = [with(StringComparer.Ordinal)];
    private readonly CancellationTokenSource _stop = new();
    private readonly List<HttpSeenRequest> _seen = [];
    private readonly Lock _gate = new();
    private readonly Task _accepting;
    private int _connections;

    public HttpLocalServer(Func<HttpSeenRequest, HttpLocalResponse> respond)
        : this(respond: respond, keyHeader: null)
    { }

    /// <summary>
    /// Creates a server that answers the paths set with <see cref="Answer"/> and refuses the others with status 404.
    /// </summary>
    /// <param name="keyHeader">The name of the header that holds the API key of a request, which <see cref="KeyOf"/> reads and <c language="text">{key}</c> in an answer stands for.</param>
    public HttpLocalServer(string keyHeader)
        : this(respond: null, keyHeader: keyHeader)
    { }

    private HttpLocalServer(Func<HttpSeenRequest, HttpLocalResponse>? respond, string? keyHeader)
    {
        if (respond is null)
            ArgumentNullException.ThrowIfNull(keyHeader);

        _keyHeader = keyHeader;
        _respond = respond ?? Route;
        _listener.Start();
        _accepting = AcceptAsync();
    }

    public int Port
        => (_listener.LocalEndpoint is IPEndPoint endpoint) ? endpoint.Port : 0;

    public int Connections
        => Volatile.Read(ref _connections);

    public IReadOnlyList<HttpSeenRequest> Seen
    {
        get
        {
            lock (_gate)
            {
                return [.. _seen];
            }
        }
    }

    /// <summary>
    /// Sets the answer of a path, with its query, to a JSON body.
    /// </summary>
    /// <remarks>
    /// <c language="text">{key}</c> in the body stands for the API key header of the request.
    /// </remarks>
    public void Answer(string path, string body, int status = 200)
    {
        lock (_gate)
        {
            _routes[path] = (status, body);
        }
    }

    /// <summary>
    /// The API key header of the last request for a path, or <see langword="null"/> when the request had none.
    /// </summary>
    /// <exception cref="KeyNotFoundException">No request asked for the path.</exception>
    /// <exception cref="InvalidOperationException">The server was created with an answering function and has no key header.</exception>
    public string? KeyOf(string path)
        => RequestOf(path).Header(_keyHeader ?? throw new InvalidOperationException("The server has no key header."));

    /// <summary>
    /// The last request for a path, with its content type and its body.
    /// </summary>
    /// <exception cref="KeyNotFoundException">No request asked for the path.</exception>
    public HttpSeenRequest RequestOf(string path)
    {
        lock (_gate)
        {
            return _seen.FindLast(request => string.Equals(request.Uri.PathAndQuery, path, StringComparison.Ordinal)) ?? throw new KeyNotFoundException($"No request asked for {path}.");
        }
    }

    public Uri CreateAddress(string host)
        => new UriBuilder(Uri.UriSchemeHttp, host, Port).Uri;

    public void Dispose()
    {
        _stop.Cancel();
        _listener.Stop();
        _accepting.GetAwaiter().GetResult();
        _listener.Dispose();
        _stop.Dispose();
    }

    private HttpLocalResponse Route(HttpSeenRequest request)
    {
        (int status, string body) answer;
        lock (_gate)
        {
            answer = _routes.GetValueOrDefault(request.Uri.PathAndQuery, (404, string.Empty));
        }

        string key = request.Header(_keyHeader ?? string.Empty) ?? string.Empty;
        return new HttpLocalResponse() { Status = answer.status, Body = Encoding.UTF8.GetBytes(answer.body.Replace("{key}", key, StringComparison.Ordinal)) };
    }

    private async Task AcceptAsync()
    {
        // Kept to the end, so that Dispose waits for every connection and throws what failed in one.
        List<Task> serving = [];
        try
        {
            while (!_stop.IsCancellationRequested)
            {
                TcpClient client = await _listener.AcceptTcpClientAsync(_stop.Token);
                Interlocked.Increment(ref _connections);
                serving.Add(ServeAsync(client));
            }
        }
        catch (Exception exception) when (exception is OperationCanceledException or ObjectDisposedException or SocketException)
        {
            // The server was disposed, which ends the loop.
        }

        await Task.WhenAll(serving);
    }

    private async Task ServeAsync(TcpClient client)
    {
        using (client)
        {
            try
            {
                NetworkStream stream = client.GetStream();
                while (!_stop.IsCancellationRequested)
                {
                    HttpSeenRequest? request = await ReadRequestAsync(stream);
                    if (request is null)
                        return;

                    lock (_gate)
                    {
                        _seen.Add(request);
                    }

                    HttpLocalResponse response = _respond(request);
                    await stream.WriteAsync(response.ToBytes(), _stop.Token);
                }
            }
            catch (Exception exception) when (exception is IOException or OperationCanceledException or ObjectDisposedException or SocketException)
            {
                // The client or the server closed the connection.
            }
        }
    }

    private async Task<HttpSeenRequest?> ReadRequestAsync(NetworkStream stream)
    {
        List<byte> head = [];
        byte[] one = new byte[1];
        while (head.Count is < 4 || !(head[^4] is 13 && head[^3] is 10 && head[^2] is 13 && head[^1] is 10))
        {
            if (await stream.ReadAsync(one, _stop.Token) is 0)
                return null;

            head.Add(one[0]);
        }

        string[] lines = Encoding.ASCII.GetString([.. head]).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        string[] requestLine = lines[0].Split(' ');
        Dictionary<string, string> headers = [with(StringComparer.OrdinalIgnoreCase)];
        for (int index = 1; index < lines.Length; index++)
        {
            int colon = lines[index].IndexOf(':', StringComparison.Ordinal);
            headers[lines[index][..colon]] = lines[index][(colon + 1)..].Trim();
        }

        byte[] body = await ReadBodyAsync(stream, headers);
        Uri uri = new($"{Uri.UriSchemeHttp}://{headers["Host"]}{requestLine[1]}");
        return new HttpSeenRequest(new HttpMethod(requestLine[0]), uri, headers, body);
    }

    private async Task<byte[]> ReadBodyAsync(NetworkStream stream, Dictionary<string, string> headers)
    {
        if (headers.TryGetValue("Content-Length", out string? length))
        {
            byte[] whole = new byte[int.Parse(length, CultureInfo.InvariantCulture)];
            await stream.ReadExactlyAsync(whole, _stop.Token);
            return whole;
        }

        if (!headers.ContainsKey("Transfer-Encoding"))
            return [];

        // A JSON body announces no length and comes in chunks. Bytes that stay unread would be taken for the next request of the connection.
        List<byte> body = [];
        while (true)
        {
            byte[] chunk = new byte[int.Parse(await ReadLineAsync(stream), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture)];
            await stream.ReadExactlyAsync(chunk, _stop.Token);
            await ReadLineAsync(stream);
            if (chunk.Length is 0)
                return [.. body];

            body.AddRange(chunk);
        }
    }

    private async Task<string> ReadLineAsync(NetworkStream stream)
    {
        List<byte> line = [];
        byte[] one = new byte[1];
        while (line.Count is < 2 || !(line[^2] is 13 && line[^1] is 10))
        {
            await stream.ReadExactlyAsync(one, _stop.Token);
            line.Add(one[0]);
        }

        return Encoding.ASCII.GetString([.. line[..^2]]);
    }
}
