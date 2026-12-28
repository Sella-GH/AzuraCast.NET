using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// Builds the request of an operation and sends it, as a call of the API or as the audio of a DJ.
/// </summary>
/// <param name="client">The client of the server.</param>
/// <param name="operationsFile">The list of operations, next to which the files that an operation names are.</param>
/// <param name="clock">The clock of the time limit of an audio source.</param>
internal sealed class RequestSender(HttpClient client, string operationsFile, TimeProvider clock)
{
    internal const string ApiKeyHeader = "X-API-Key";
    private const string DefaultUploadField = "file";

    /// <summary>
    /// A key of the right shape that no server has issued: 16 hex characters, a colon and 32 hex characters.
    /// </summary>
    private const string UnknownApiKey = "0000000000000000:00000000000000000000000000000000";

    internal static string GetApiKey(RecorderOperation operation, AnonymisationContext context, string? limitedApiKey = null)
        => operation switch
        {
            { NoKey: true } => string.Empty,
            { WrongKey: true } => UnknownApiKey,
            { LimitedKey: true } => limitedApiKey ?? string.Empty,
            _ => context.ApiKey ?? string.Empty
        };

    internal static bool IsTransferFailure(Exception exception)
        => exception is HttpRequestException or TaskCanceledException or IOException;

    internal static async Task<HttpRequestMessage> CreateRequestAsync(RecorderOperation operation, string path, string apiKey, string operationsFile, IReadOnlyDictionary<string, string>? captured, CancellationToken cancellationToken)
    {
        HttpRequestMessage request = new(new HttpMethod(operation.Method), new Uri(path, UriKind.Relative));
        // The library asks for JSON, so the recording sees what the library will see.
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));
        if (apiKey.Length is > 0)
            request.Headers.Add(ApiKeyHeader, apiKey);

        if (operation is { BodyFile: null, UploadFile: null })
            return request;

        string folder = GetFolder(operationsFile);
        if (operation.BodyFile is not null)
        {
            string body = await File.ReadAllTextAsync(Path.Join(folder, operation.BodyFile), cancellationToken);
            request.Content = new StringContent(CaptureLanguage.ResolveBody(body, captured), Encoding.UTF8, MediaTypeNames.Application.Json);
        }

        if (operation.UploadFile is not null)
        {
            string file = Path.Join(folder, operation.UploadFile);
            request.Content = await CreateUploadAsync(file, operation.UploadField ?? DefaultUploadField, cancellationToken);
        }

        return request;
    }

    /// <summary>
    /// Sends an operation, in a web session of its user when it names a login file, or as an audio source when it has one.
    /// </summary>
    /// <returns>The answer, or <see langword="null"/> when nothing could be sent because the login failed or the port is unknown.</returns>
    public async Task<RecorderAnswer?> SendAsync(RecorderOperation operation, string path, string apiKey, IReadOnlyDictionary<string, string> captured, CancellationToken cancellationToken)
    {
        if (operation.Source is { } source)
            return await SendSourceAsync(source, captured, cancellationToken);

        using WebSession? session = await OpenSessionAsync(operation, captured, cancellationToken);
        if (operation.LoginFile is not null && session is null)
            return null;

        string sentKey = (session is null) ? apiKey : string.Empty;

        using HttpRequestMessage request = await CreateRequestAsync(operation, path, sentKey, operationsFile, captured, cancellationToken);
        if (session is not null)
            request.Headers.Add(WebSession.CsrfHeader, session.CsrfToken);

        HttpResponseMessage response = await (session?.Client ?? client).SendAsync(request, cancellationToken);
        return new RecorderAnswer() { Response = response, Text = await response.Content.ReadAsStringAsync(cancellationToken) };
    }

    private static string GetFolder(string operationsFile)
        => Path.GetDirectoryName(Path.GetFullPath(operationsFile)) ?? string.Empty;

#pragma warning disable CA2000 // The form owns the part and the request owns the form (2026-12-13).
    private static async Task<MultipartFormDataContent> CreateUploadAsync(string file, string field, CancellationToken cancellationToken)
    {
        ByteArrayContent part = new(await File.ReadAllBytesAsync(file, cancellationToken));
        part.Headers.ContentType = new MediaTypeHeaderValue(MediaTypeNames.Application.Octet);
        return new MultipartFormDataContent() { { part, field, Path.GetFileName(file) } };
    }
#pragma warning restore CA2000

    private async Task<WebSession?> OpenSessionAsync(RecorderOperation operation, IReadOnlyDictionary<string, string> captured, CancellationToken cancellationToken)
    {
        if (operation.LoginFile is null || client.BaseAddress is not { } baseUrl)
            return null;

        string loginText = await File.ReadAllTextAsync(Path.Join(GetFolder(operationsFile), operation.LoginFile), cancellationToken);
        using JsonDocument login = JsonDocument.Parse(CaptureLanguage.ResolveBody(loginText, captured));
        string? username = login.RootElement.GetProperty("username").GetString();
        string? password = login.RootElement.GetProperty("password").GetString();
        return (username is null || password is null)
            ? null
            : await WebSession.OpenAsync(baseUrl, username, password, cancellationToken);
    }

    private async Task<RecorderAnswer?> SendSourceAsync(RecorderSource source, IReadOnlyDictionary<string, string> captured, CancellationToken cancellationToken)
    {
        if (client.BaseAddress is not { } baseUrl || !int.TryParse(CaptureLanguage.ResolveBody(source.Port, captured), NumberStyles.None, CultureInfo.InvariantCulture, out int port))
            return null;

        string login = source.Username + ":" + CaptureLanguage.ResolveBody(source.Password, captured);
        using ByteArrayContent audio = new(await File.ReadAllBytesAsync(Path.Join(GetFolder(operationsFile), source.File), cancellationToken));
        audio.Headers.ContentType = new MediaTypeHeaderValue("audio/mpeg");

        UriBuilder address = new(baseUrl) { Port = port, Path = "/" };
        using HttpRequestMessage request = new(HttpMethod.Put, address.Uri) { Content = audio };
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(login)));
        request.Headers.ExpectContinue = false;

        // The server answers only when the session ends, so the time limit is the normal end of the session.
        using CancellationTokenSource limit = new(TimeSpan.FromSeconds(source.Seconds), clock);
        using CancellationTokenSource session = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, limit.Token);
        try
        {
            HttpResponseMessage response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, session.Token);
            return new RecorderAnswer() { Response = response, Text = await response.Content.ReadAsStringAsync(session.Token) };
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
#pragma warning disable CA2000 // The receiver of the answer disposes its response (2026-12-24).
            return new RecorderAnswer() { Response = new HttpResponseMessage(HttpStatusCode.OK), Text = string.Empty };
#pragma warning restore CA2000
        }
    }
}
