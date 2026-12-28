using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Operations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// What the tests of the log events share: the fake values that must never reach a record, the calls that send them, and the lookup of records by event ID.
/// </summary>
internal static class LoggingTestKit
{
    public const string Host = ResponseAnonymiser.Host;
    public const string QueryValue = "SECRET-DIR";
    public const string BodyText = "SECRET-BODY-TEXT";
    public const string TraceDirectoryPath = "/api/station/1/files/list";
    public const string UploadText = "FAKE-UPLOAD-PAYLOAD-0001";
    public const string AudioText = "FAKE-AUDIO";
    public const string CookieValue = "FAKE-COOKIE";
    public const string Cookie = $"session={CookieValue}";

    /// <summary>
    /// Sends the call that lists a directory with a query that holds <see cref="QueryValue"/>.
    /// </summary>
    public static async Task ListFilesAsync(HttpTestHost host)
    {
        ArgumentNullException.ThrowIfNull(host);

        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastFileList>> request = new(StationsMediaOperations.GetStationFileList);
        request.With("station_id", 1).With("currentDirectory", QueryValue).With("flushCache", value: true);
        IReadOnlyList<AzuraCastFileList> files = await host.Sender.SendAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);

        Assert.Empty(files);
    }

    /// <summary>
    /// Sends the call that creates a playlist, whose JSON body is <see cref="RecordedKit.PlaylistBody"/>.
    /// </summary>
    public static async Task CreatePlaylistAsync(HttpTestHost host)
    {
        ArgumentNullException.ThrowIfNull(host);

        AzuraCastRequestBuilder<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> request = new(StationsPlaylistsOperations.AddPlaylist);
        AzuraCastStationPlaylistCreateRequest body = new() { Name = "Morning" };
        request.With("station_id", 1).WithBody(body);

        await host.Sender.SendAsync(HttpTestHost.CreateConnection(), request, TestContext.Current.CancellationToken);
    }

    /// <summary>
    /// Requires that a text holds no key, host, query value, body text or header name of the requests of these tests.
    /// </summary>
    private static void AssertNoSensitiveData(string? text, string key = HttpTestHost.Key, string host = Host)
    {
        if (text is null)
            return;

        Assert.DoesNotContain(key, text, StringComparison.Ordinal);
        Assert.DoesNotContain(host, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(QueryValue, text, StringComparison.Ordinal);
        Assert.DoesNotContain("currentDirectory", text, StringComparison.Ordinal);
        Assert.DoesNotContain(BodyText, text, StringComparison.Ordinal);
        Assert.DoesNotContain(RecordedAzuraCastClient.KeyHeader, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Accept", text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("User-Agent", text, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Requires that no record at Debug or above carries sensitive data in its message, its structured values or its exception, and returns how many it checked.
    /// </summary>
    /// <param name="logs">The collected records.</param>
    /// <param name="libraryOnly"><see langword="true"/> to check only the records of the library's category, because the telemetry of Polly reports the message of an exception, which no event of the library does.</param>
    /// <param name="key">The API key that no record may carry.</param>
    /// <param name="host">The host that no record may carry.</param>
    public static int AssertNoRecordCarriesSensitiveData(FakeLogCollector logs, bool libraryOnly = false, string key = HttpTestHost.Key, string host = Host)
    {
        return AssertRecords(logs, IsChecked, text => AssertNoSensitiveData(text, key, host));

        bool IsChecked(FakeLogRecord record)
            => record.Level is >= LogLevel.Debug && (!libraryOnly || string.Equals(record.Category, AzuraCastLog.CategoryName, StringComparison.Ordinal));
    }

    /// <summary>
    /// Passes the message, the structured values and the exception of every selected record to a check, and returns how many records it selected.
    /// </summary>
    /// <param name="logs">The collected records.</param>
    /// <param name="isSelected">Tells whether a record is checked.</param>
    /// <param name="assertText">The check of one text, which gets <see langword="null"/> for a value that a record lacks.</param>
    public static int AssertRecords(FakeLogCollector logs, Func<FakeLogRecord, bool> isSelected, Action<string?> assertText)
    {
        ArgumentNullException.ThrowIfNull(logs);
        ArgumentNullException.ThrowIfNull(isSelected);
        ArgumentNullException.ThrowIfNull(assertText);

        int selected = 0;
        foreach (FakeLogRecord record in logs.GetSnapshot().Where(isSelected))
        {
            selected++;
            assertText(record.Message);
            assertText(record.Exception?.ToString());
            foreach (KeyValuePair<string, string?> pair in record.StructuredState ?? [])
            {
                assertText(pair.Key);
                assertText(pair.Value);
            }
        }

        return selected;
    }

    /// <summary>
    /// Creates the host with the minimum level of its log, which is Debug unless a test needs the Trace records.
    /// </summary>
    public static HttpTestHost CreateHost(HttpMessageHandler primaryHandler, Action<HttpStandardResilienceOptions>? configureResilience = null, TimeSpan? bodyTimeout = null, TimeSpan? transferTimeout = null, bool logSensitiveData = false, LogLevel minimumLevel = LogLevel.Debug)
        => new(primaryHandler, configureResilience, bodyTimeout, timeProvider: null, transferTimeout, configureBuilders: null, logSensitiveData, minimumLevel);

    public static FakeHttpHandler AnsweringList()
        => FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json("[]"));

    public static IReadOnlyList<FakeLogRecord> WithId(FakeLogCollector logs, int id)
    {
        ArgumentNullException.ThrowIfNull(logs);

        return [.. logs.GetSnapshot().Where(record => record.Id.Id == id)];
    }

    public static IReadOnlyList<FakeLogRecord> OfLibrary(FakeLogCollector logs)
    {
        ArgumentNullException.ThrowIfNull(logs);

        return [.. logs.GetSnapshot().Where(static record => string.Equals(record.Category, AzuraCastLog.CategoryName, StringComparison.Ordinal))];
    }

    public static string State(FakeLogRecord record, string name)
    {
        ArgumentNullException.ThrowIfNull(record);

        return record.GetStructuredStateValue(name) ?? throw new InvalidOperationException($"The record has no value named {name}.");
    }

    /// <summary>
    /// Opens the event stream of the live feed at the test host, with an optional query.
    /// </summary>
    public static async Task<AzuraCastDownload> OpenEventStreamAsync(HttpTestHost host, string query = "", TimeSpan? connectTimeout = null)
    {
        ArgumentNullException.ThrowIfNull(host);

        Uri address = new($"https://{Host}{FakeLiveFeedHandler.FeedPath}{query}");
        return await host.Sender.SendEventStreamAsync(HttpTestHost.CreateConnection(), address, connectTimeout ?? TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken);
    }
}
