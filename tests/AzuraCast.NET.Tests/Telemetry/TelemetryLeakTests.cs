using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying.Live;

using Xunit;

namespace AzuraCast.NET.Tests.Telemetry;

/// <summary>
/// No text of a span or a measurement holds a host, a key, a query, a filled-in path value or an exception message.
/// </summary>
[Collection(nameof(TelemetryListening))]
public sealed class TelemetryLeakTests
{
    private const string Query = "secret-query.mp3";
    private const string PathValue = "secret-path-value";
    private const string Message = "secret-message";
    private const string FileName = "secret-upload.mp3";

    [Fact]
    public async Task ARefusedCallShowsNoneOfItsValuesAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(HttpStatusCode.NotFound, MediaTypeNames.Application.Json, $$"""{"code":404,"type":"{{Message}}","message":"{{Message}}","formatted_message":"{{Message}}","extra_data":[],"success":false}""");
        using TelemetryHost host = new(mockServer);
        await using MemoryStream file = new([1, 2, 3]);
        using TelemetryRecorder recorder = new();

        AzuraCastException exception = await Assert.ThrowsAnyAsync<AzuraCastException>(async () => await host.Client.Station(PathValue).Media.DownloadByPathAsync(Query, TestContext.Current.CancellationToken));
        await Assert.ThrowsAnyAsync<AzuraCastException>(async () => await host.Client.Station(7).Media.UploadAsync(file, FileName, cancellationToken: TestContext.Current.CancellationToken));

        Assert.Contains(Message, exception.Message, StringComparison.Ordinal);
        Assert.Contains(PathValue, mockServer.Seen[0].Uri.AbsolutePath, StringComparison.Ordinal);
        Assert.Contains(Query, mockServer.Seen[0].Uri.Query, StringComparison.Ordinal);
        Assert.Equal(2, recorder.Spans.Count);
        AssertClean(recorder, [TelemetryHost.Host, TelemetryHost.Key, Query, PathValue, Message, FileName]);
    }

    [Fact]
    public async Task AFailureThatNamesTheHostShowsNoneOfItsTextAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => throw new HttpRequestException($"{Message} ({TelemetryHost.Host}:443)"));
        using TelemetryHost host = new(stubServer);
        using TelemetryRecorder recorder = new();

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await host.Client.Station(7).Media.GetWaveformAsync(PathValue, TestContext.Current.CancellationToken));

        Assert.Contains(TelemetryHost.Host, exception.ToString(), StringComparison.Ordinal);
        Assert.Single(recorder.Spans);
        AssertClean(recorder, [TelemetryHost.Host, TelemetryHost.Key, PathValue, Message]);
    }

    [Fact]
    public async Task TheLiveFeedShowsNeitherItsStationNorItsQueryAsync()
    {
        using LiveFeedHost host = LiveFeedHost.ForStationOne();
        host.Handler.EnqueueEnding(string.Concat(LiveFeedFrames.Frames));
        using TelemetryRecorder recorder = new();

        await LiveFeedHost.TakeAsync(host.NowPlaying.WatchAsync([1], TestContext.Current.CancellationToken), 1);

        Assert.Contains(AzuraCastNowPlayingWatcher.ConnectKey, Assert.Single(host.Handler.Requests).Uri.Query, StringComparison.Ordinal);
        AssertClean(recorder, [RecordedAzuraCastClient.BaseAddress.Host, RecordedAzuraCastClient.Key, "station_1", AzuraCastNowPlayingWatcher.ConnectKey]);
    }

    private static void AssertClean(TelemetryRecorder recorder, IReadOnlyList<string> secrets)
    {
        List<string> texts = [];
        foreach (Activity span in recorder.Spans)
        {
            texts.AddRange([span.OperationName, span.DisplayName, span.StatusDescription ?? string.Empty, span.TraceStateString ?? string.Empty]);
            AddTags(texts, span.TagObjects);
            foreach (ActivityEvent item in span.Events)
            {
                texts.Add(item.Name);
                AddTags(texts, item.Tags);
            }
        }

        foreach (TelemetryMeasurement measurement in recorder.Measurements)
        {
            texts.Add(measurement.Instrument);
            AddTags(texts, measurement.Tags);
        }

        Assert.NotEmpty(texts);
        foreach (string secret in secrets)
        {
            Assert.DoesNotContain(texts, text => text.Contains(secret, StringComparison.OrdinalIgnoreCase));
        }
    }

    private static void AddTags(List<string> texts, IEnumerable<KeyValuePair<string, object?>> tags)
    {
        foreach (KeyValuePair<string, object?> tag in tags)
        {
            texts.Add(tag.Key);
            texts.Add(Convert.ToString(tag.Value, CultureInfo.InvariantCulture) ?? string.Empty);
        }
    }
}
