using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// Calls the operations against a local AzuraCast, anonymises the answers and writes one fixture per call.
/// </summary>
internal sealed class FixtureRecorder(ILogger<FixtureRecorder> logger)
{
    private const string LimitedKeyName = "limitedKey";
    private const int WaitAttempts = 60;

    /// <summary>
    /// The response headers a test may need.
    /// </summary>
    /// <remarks>
    /// Every other header says nothing about the API.
    /// </remarks>
    private static readonly string[] KeptHeaders = ["Retry-After", "Location", "Allow", "WWW-Authenticate"];
    private static readonly TimeSpan WaitInterval = TimeSpan.FromMilliseconds(500);
    private readonly ContextCollector _collector = new(logger);

    /// <summary>
    /// Gets the key that the operations with <see cref="RecorderOperation.LimitedKey"/> send while no earlier operation has captured one, or <see langword="null"/> for none.
    /// </summary>
    public string? LimitedApiKey { get; init; }

    /// <summary>
    /// Gets the clock whose moment the dates in braces take, see <see cref="MovingValues"/>.
    /// </summary>
    public TimeProvider Clock { get; init; } = TimeProvider.System;

    /// <summary>
    /// Records every operation of the list.
    /// </summary>
    /// <param name="baseUrl">The base URL of the server.</param>
    /// <param name="apiKey">The API key of the server, which goes only into the request header.</param>
    /// <param name="operationsFile">The JSON list of operations.</param>
    /// <param name="outputDirectory">The folder for the fixture files.</param>
    /// <param name="cancellationToken">A token to cancel the recording.</param>
    /// <returns>Zero when every operation was recorded, otherwise a positive number.</returns>
    public async Task<int> RecordAsync(Uri baseUrl, string apiKey, string operationsFile, string outputDirectory, CancellationToken cancellationToken)
    {
        List<RecorderOperation>? operations = await ReadOperationsAsync(operationsFile, cancellationToken);
        if (operations is not { Count: > 0 })
        {
            logger.MissingOperations(Path.GetFileName(operationsFile));
            return 1;
        }

        using SocketsHttpHandler handler = new() { AllowAutoRedirect = false };
        using HttpClient client = new(handler, disposeHandler: false) { BaseAddress = baseUrl, Timeout = TimeSpan.FromSeconds(30) };

        if (await _collector.CollectAsync(client, baseUrl, apiKey, cancellationToken) is not { } context)
            return 1;

        RequestSender sender = new(client, operationsFile, Clock);
        DateTimeOffset now = Clock.GetUtcNow();
        RecordingState state = new(context, in now);
        int failures = 0;
        foreach (RecorderOperation operation in operations)
        {
            // A setup operation can create what the names of the next fixtures must hide, so the names are collected again.
            if (!operation.Setup && state.Stale)
            {
                if (await _collector.CollectAsync(client, baseUrl, apiKey, cancellationToken) is not { } collected)
                    return failures + 1;

                state.Context = collected;
                state.Stale = false;
            }

            if (!await RecordOperationAsync(sender, operation, state, outputDirectory, cancellationToken))
                failures++;

            if (operation.Setup)
                state.Stale = true;
        }

        return failures;
    }

    private static async Task<List<RecorderOperation>?> ReadOperationsAsync(string file, CancellationToken cancellationToken)
    {
        if (!File.Exists(file))
            return null;

        await using FileStream stream = File.OpenRead(file);
        return await JsonSerializer.DeserializeAsync(stream, RecorderJsonContext.Default.ListRecorderOperation, cancellationToken);
    }

    private static bool IsWaitOver(string text, string condition)
    {
        int equals = condition.LastIndexOf('=', StringComparison.Ordinal);
        if (equals is < 0)
            return true;

        try
        {
            using JsonDocument document = JsonDocument.Parse(text);
            return string.Equals(CaptureLanguage.FindValue(document.RootElement, condition[..equals]), condition[(equals + 1)..], StringComparison.Ordinal);
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private bool IsRecordable(RecorderOperation operation, RecordingState state)
    {
        if (!FixtureSanitiser.IsValidName(operation.Name))
        {
            logger.InvalidOperation(operation.Name, "the name may hold only letters, digits, - and _");
            return false;
        }

        if (operation is { BodyFile: not null, UploadFile: not null })
        {
            logger.InvalidOperation(operation.Name, "it sends a body or an upload, not both");
            return false;
        }

        if (operation.Canonical?.Keys.FirstOrDefault(name => operation.Capture?.ContainsKey(name) is not true) is { } uncaptured)
        {
            logger.InvalidOperation(operation.Name, $"it gives {uncaptured} a fixed value but does not capture it");
            return false;
        }

        if (operation.Rewrite?.Keys.FirstOrDefault(name => !state.Canonical.ContainsKey(name) && operation.Canonical?.ContainsKey(name) is not true) is { } unfixed)
        {
            logger.InvalidOperation(operation.Name, $"it rewrites {unfixed}, which has no fixed value from an earlier operation");
            return false;
        }

        if (!operation.LimitedKey || !string.IsNullOrEmpty(LimitedApiKey) || state.Captured.ContainsKey(LimitedKeyName))
            return true;

        logger.InvalidOperation(operation.Name, "it needs a limited key, captured as limitedKey by an earlier operation or set as AzuraCast:LimitedApiKey");
        return false;
    }

    private static RecordedFixture CreateFixture(RecorderOperation operation, string path, HttpResponseMessage response, string text, IReadOnlyList<IdRewrite> ids, AnonymisationContext context, Dictionary<string, int> counts)
    {
        string body = FixtureSanitiser.Anonymise(CanonicalIds.Rewrite(text, ids), context, counts);
        return new RecordedFixture()
        {
            Method = operation.Method.ToUpperInvariant(),
            Path = FixtureSanitiser.Anonymise(path, context, counts),
            Status = Convert.ToInt32(response.StatusCode, CultureInfo.InvariantCulture),
            ContentType = response.Content.Headers.ContentType?.ToString(),
            Headers = KeepHeaders(response, ids, context, counts),
            Body = (body.Length is 0) ? null : body
        };
    }

    private static Dictionary<string, string> KeepHeaders(HttpResponseMessage response, IReadOnlyList<IdRewrite> ids, AnonymisationContext context, Dictionary<string, int> counts)
    {
        Dictionary<string, string> headers = [with(StringComparer.OrdinalIgnoreCase)];
        foreach (string name in KeptHeaders)
        {
            // Allow is a header of the content in .NET.
            if (response.Headers.TryGetValues(name, out IEnumerable<string>? values) || response.Content.Headers.TryGetValues(name, out values))
                headers[name] = FixtureSanitiser.Anonymise(CanonicalIds.Rewrite(string.Join(", ", values), ids), context, counts);
        }

        return headers;
    }

    private bool TryCapture(RecorderOperation operation, string text, RecordingState state)
    {
        if (operation.Capture is not { Count: > 0 })
            return true;

        try
        {
            using JsonDocument document = JsonDocument.Parse(text);
            foreach (KeyValuePair<string, string> place in operation.Capture)
            {
                if (CaptureLanguage.FindValue(document.RootElement, place.Value) is not { } value)
                {
                    logger.InvalidOperation(operation.Name, $"the answer has no value at {place.Value}");
                    return false;
                }

                state.Capture(place.Key, value, operation.Canonical?.GetValueOrDefault(place.Key));
            }

            return true;
        }
        catch (JsonException)
        {
            logger.InvalidOperation(operation.Name, "the answer is not JSON, so nothing can be captured");
            return false;
        }
    }

    private async Task<bool> WriteFixtureAsync(RecorderOperation operation, string path, HttpResponseMessage response, string text, RecordingState state, string? limitedKey, string outputDirectory, CancellationToken cancellationToken)
    {
        AnonymisationContext context = state.Context;
        Dictionary<string, int> counts = [with(StringComparer.Ordinal)];
        string shownPath = CaptureLanguage.ResolvePath(operation.Path, state.Captured, state.Canonical) ?? path;
        List<IdRewrite> ids = [.. operation.Rewrite?.Select(rewrite => new IdRewrite() { Real = state.Captured[rewrite.Key], Fixed = state.Canonical[rewrite.Key], Contexts = rewrite.Value }) ?? []];
        RecordedFixture fixture = CreateFixture(operation, shownPath, response, text, ids, context, counts);

        if (FixtureSanitiser.IsUnsafe(fixture, context, limitedKey, state.Secrets))
        {
            logger.Unsafe(operation.Name);
            return false;
        }

        string file = Path.Join(outputDirectory, operation.Name + ".json");
        await FixtureStore.WriteAsync(file, fixture, cancellationToken);
        string fileName = Path.GetFileName(file);
        logger.Recorded(operation.Name, fixture.Status, fileName);
        foreach (KeyValuePair<string, int> count in counts)
        {
            logger.Replaced(operation.Name, count.Key, count.Value);
        }

        return true;
    }

    private async Task<bool> RecordOperationAsync(RequestSender sender, RecorderOperation operation, RecordingState state, string outputDirectory, CancellationToken cancellationToken)
    {
        if (!IsRecordable(operation, state))
            return false;

        AnonymisationContext context = state.Context;
        if (CaptureLanguage.ResolvePath(operation.Path, state.Captured) is not { } path)
        {
            logger.InvalidOperation(operation.Name, "its path names a value that no earlier operation captured");
            return false;
        }

        try
        {
            if (operation.DelaySeconds is > 0)
                await Task.Delay(TimeSpan.FromSeconds(operation.DelaySeconds), Clock, cancellationToken);

            string? limitedKey = state.Captured.GetValueOrDefault(LimitedKeyName) ?? LimitedApiKey;
            string apiKey = RequestSender.GetApiKey(operation, context, limitedKey);
            RecorderAnswer? sent = await sender.SendAsync(operation, path, apiKey, state.Captured, cancellationToken);
            for (int attempt = 1; sent is { } waiting && operation.WaitFor is { } condition && !IsWaitOver(waiting.Text, condition) && attempt is < WaitAttempts; attempt++)
            {
                waiting.Response.Dispose();
                await Task.Delay(WaitInterval, Clock, cancellationToken);
                sent = await sender.SendAsync(operation, path, apiKey, state.Captured, cancellationToken);
            }

            if (sent is not { } answer)
            {
                logger.InvalidOperation(operation.Name, "nothing could be sent, because the login of its user failed or its audio source names no known port");
                return false;
            }

            if (operation.WaitFor is { } expected && !IsWaitOver(answer.Text, expected))
            {
                answer.Response.Dispose();
                logger.InvalidOperation(operation.Name, "the answer did not show the awaited value in time");
                return false;
            }

            using HttpResponseMessage response = answer.Response;
            string text = answer.Text;

            if (operation.Setup)
            {
                int status = Convert.ToInt32(response.StatusCode, CultureInfo.InvariantCulture);
                logger.Sent(operation.Name, status);
            }

            return TryCapture(operation, text, state) && (operation.Setup || await WriteFixtureAsync(operation, path, response, text, state, limitedKey, outputDirectory, cancellationToken));
        }
        catch (Exception exception) when (RequestSender.IsTransferFailure(exception))
        {
            // Only the type is logged: the message of a connection error names the host.
            logger.OperationFailed(operation.Name, exception.GetType().Name);
            return false;
        }
    }
}
