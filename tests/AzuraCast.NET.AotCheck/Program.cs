using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Http;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Operations;
using AzuraCast.Api.PublicApi;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations;
using AzuraCast.Api.Stations.Media;
using AzuraCast.Api.Stations.Playlists;
using AzuraCast.Api.Stations.Reports;
using AzuraCast.Api.Stations.Webhooks;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace AzuraCast.NET.AotCheck;

/// <summary>
/// A consumer of the library that is published with native AOT, so the publish reports every trimming and AOT warning of the code it reaches.
/// </summary>
[SuppressMessage("Maintainability", "CA1506:Avoid excessive class coupling", Justification = "The check calls as much of the library as it can, so that the publish sees the warnings of that code, and a split would only move the same calls apart (2026-12-25).")]
internal static class Program
{
#pragma warning disable S1075 // The address is a stub that no request leaves the process for (2026-12-13).
    private const string StubAddress = "https://radio.example/";
#pragma warning restore S1075
    private const string StubKey = "FAKE-KEY-0001";

    public static async Task<int> Main(string[] args)
    {
        ServiceCollection services = new();
        services.AddAzuraCast("main", ConfigureAreas);

        await using ServiceProvider provider = BuildProvider(services);
        _ = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        using HttpClient client = provider.GetRequiredService<IHttpClientFactory>().CreateClient();
#if AOT_CHECK_UNSAFE
        string typeName = (args.Length is > 0)
            ? args[0]
            : string.Empty;
        Console.WriteLine(UnsafeReflection.Create(typeName));
#endif

        Console.WriteLine($"{nameof(IAzuraCastClient)} resolved, {args.Length} argument(s).");
        return (CheckModels() && CheckApplicationSerialisation() && await CheckUnionsAsync() && await CheckHttpAsync() && await CheckClientAsync() && await CheckAreasAsync() && await CheckTelemetryAsync())
            ? 0
            : 1;
    }

    /// <summary>
    /// Sends a request through the registered clients, the resilience pipeline and the sender to a stub server, so the publish reports the warnings of the HTTP core.
    /// </summary>
    private static async Task<bool> CheckHttpAsync()
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddAzuraCastHttpClient(AzuraCastHttpClientNames.Shared).Client.ConfigurePrimaryHttpMessageHandler(static () => new AreaHandler());
        await using ServiceProvider provider = BuildProvider(services);
        AzuraCastHttpSender sender = new
        (
            provider.GetRequiredService<IHttpClientFactory>(),
            AzuraCastHttpClientNames.Shared,
            provider.GetRequiredService<ILoggerFactory>().CreateLogger(AzuraCastLog.CategoryName),
            TimeProvider.System,
            static () => AzuraCastHttpSender.DefaultBodyTimeout,
            static () => AzuraCastHttpClientRegistration.DefaultTransferTimeout,
            static () => AzuraCastHttpSender.DefaultUploadChunkSize,
            static () => false
        );
        AzuraCastConnection connection = new(new Uri(StubAddress), StubKey);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> request = new(PublicApiOperations.GetStatus);

        AzuraCastSystemStatus status = await sender.SendAsync(connection, request, CancellationToken.None).ConfigureAwait(false);

        Console.WriteLine(status.Online);
        return status.Online;
    }

    /// <summary>
    /// Registers an instance from configuration, validates its options and calls the stub server through the client that the factory makes, so the publish reports the warnings of the binder, the options validation and the registration.
    /// </summary>
    private static async Task<bool> CheckClientAsync()
    {
        Dictionary<string, string?> values = new(StringComparer.Ordinal)
        {
            ["AzuraCast:Main:BaseAddress"] = StubAddress,
            ["AzuraCast:Main:ApiKey"] = StubKey,
            ["AzuraCast:Main:AttemptTimeout"] = "00:00:05",
            ["AzuraCast:Main:TransferTimeout"] = "00:10:00",
            ["AzuraCast:Main:UploadChunkSize"] = "1048576"
        };
        IConfigurationRoot configuration = new ConfigurationBuilder().AddInMemoryCollection(values).Build();
        ServiceCollection services = new();
        services.AddLogging();
        services.AddAzuraCast("main", configuration.GetSection("AzuraCast:Main"), static builder => builder.ConfigurePrimaryHttpMessageHandler(static () => new AreaHandler()));
        await using ServiceProvider provider = BuildProvider(services);
        AzuraCastClientOptions options = provider.GetRequiredService<IOptionsMonitor<AzuraCastClientOptions>>().Get("main");
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("main");
        if (client is not AzuraCastApiClient api)
            return false;

        AzuraCastClientContext context = api.Context;
        AzuraCastConnection connection = await context.ResolveAsync(AzuraCastOperationScope.Public, station: null, CancellationToken.None).ConfigureAwait(false);
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSystemStatus> request = new(PublicApiOperations.GetStatus);

        AzuraCastSystemStatus status = await context.Sender.SendAsync(connection, request, CancellationToken.None).ConfigureAwait(false);

        Console.WriteLine($"{options.BaseAddress} {status.Online} {AzuraCastClient.Create(connection) is not null}");
        return status.Online && options.AttemptTimeout == TimeSpan.FromSeconds(5) && string.Equals(connection.ApiKey, StubKey, StringComparison.Ordinal);
    }

    /// <summary>
    /// Calls one method of each kind through the client: a read, a write with a body, an upload, a download, the pages of a list, a sorted and filtered list and the now-playing watch.
    /// </summary>
    private static async Task<bool> CheckAreasAsync()
    {
        ServiceCollection services = new();
        services.AddLogging();
        services.AddAzuraCast("areas", ConfigureAreas, static builder => builder.ConfigurePrimaryHttpMessageHandler(static () => new AreaHandler()));
        await using ServiceProvider provider = BuildProvider(services);
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("areas");
        IAzuraCastStation station = client.Station(1L);
        AzuraCastStationWebhookDiscordCreateRequest hook = new() { Name = "Hook" };

        AzuraCastSystemStatus status = await client.PublicApi.GetStatusAsync(CancellationToken.None).ConfigureAwait(false);
        AzuraCastStationWebhook webhook = await station.Webhooks.CreateAsync(hook, CancellationToken.None).ConfigureAwait(false);
        await using MemoryStream content = new([1, 2, 3]);
        await station.Media.UploadAsync(content, "song.mp3", cancellationToken: CancellationToken.None).ConfigureAwait(false);
        await using AzuraCastDownload download = await station.Media.DownloadAsync(1L, CancellationToken.None).ConfigureAwait(false);
        await using MemoryStream copy = new();
        await download.Stream.CopyToAsync(copy, CancellationToken.None).ConfigureAwait(false);

        long rows = 0;
        AzuraCastPage<AzuraCastDetailedSongHistory> history;
        long number = 1;
        do
        {
            AzuraCastPageRequest pageRequest = new() { Number = number++, Size = 1 };
            history = await station.Reports.ListHistoryPageAsync(pageRequest, cancellationToken: CancellationToken.None).ConfigureAwait(false);
            rows += history.Rows.Count;
        }
        while (history.Number < history.TotalPages);

        AzuraCastPageRequest afterTheLast = new() { Number = number, Size = 1 };
        AzuraCastPage<AzuraCastDetailedSongHistory> empty = await station.Reports.ListHistoryPageAsync(afterTheLast, cancellationToken: CancellationToken.None).ConfigureAwait(false);
        bool paged = rows is 2 && history.Number is 2 && empty.Rows.Count is 0;

        AzuraCastStationReportsListRequestsQuery played = new() { Type = AzuraCastStationReportSongRequestType.History, SortBy = AzuraCastSongSortField.Artist, SortOrder = AzuraCastSortOrder.Descending };
        IReadOnlyList<AzuraCastStationReportSongRequest> requests = await station.Reports.ListRequestsAsync(played, CancellationToken.None).ConfigureAwait(false);
        bool sorted = requests.Count is 1;

        using CancellationTokenSource cancelled = new();
        await cancelled.CancelAsync().ConfigureAwait(false);
        bool watchStopped = false;
        try
        {
            IAsyncEnumerator<AzuraCastNowPlayingUpdate> updates = client.PublicApi.NowPlaying.WatchAsync([1L], cancelled.Token).GetAsyncEnumerator(cancelled.Token);
            await using (updates.ConfigureAwait(false))
            {
                _ = await updates.MoveNextAsync().ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
            watchStopped = true;
        }

        Console.WriteLine($"{status.Online} {webhook is AzuraCastStationWebhookDiscord} {copy.Length} {paged} {sorted} {watchStopped}");
        return status.Online && webhook is AzuraCastStationWebhookDiscord && copy.Length is 3 && paged && sorted && watchStopped;
    }

    private static async Task<bool> CheckTelemetryAsync()
    {
        const string Name = "AzuraCast.Api";
        List<string> recorded = [];
        using ActivityListener spans = new()
        {
            ShouldListenTo = static source => string.Equals(source.Name, Name, StringComparison.Ordinal),
            Sample = static (ref _) => ActivitySamplingResult.AllData,
            ActivityStopped = span => recorded.Add($"{span.OperationName} {span.GetTagItem("error.type")}")
        };
        ActivitySource.AddActivityListener(spans);
        using MeterListener meter = new()
        {
            InstrumentPublished = static (instrument, listener) =>
            {
                if (string.Equals(instrument.Meter.Name, Name, StringComparison.Ordinal))
                    listener.EnableMeasurementEvents(instrument);
            }
        };
        meter.SetMeasurementEventCallback<double>((instrument, _, tags, _) => recorded.Add($"{instrument.Name} {tags.Length}"));
        meter.Start();

        ServiceCollection services = new();
        services.AddAzuraCast("telemetry", ConfigureAreas, static builder => builder.ConfigurePrimaryHttpMessageHandler(static () => new AreaHandler()));
        await using ServiceProvider provider = BuildProvider(services);
        IAzuraCastClient client = provider.GetRequiredKeyedService<IAzuraCastClient>("telemetry");
        _ = await client.PublicApi.GetStatusAsync(CancellationToken.None).ConfigureAwait(false);
        try
        {
            _ = await client.Station(1L).Media.ListAsync(cancellationToken: CancellationToken.None).ConfigureAwait(false);
        }
        catch (AzuraCastResponseFormatException)
        {
            // The handler answers with an object where the call expects a list, so the span carries the name of this type.
        }

        string text = string.Join('|', recorded);
        Console.WriteLine(text);
        return string.Equals(text, "azuracast.client.operation.duration 3|getStatus |azuracast.client.operation.duration 4|getFiles AzuraCast.Api.Errors.AzuraCastResponseFormatException", StringComparison.Ordinal);
    }

#pragma warning disable RS0030 // Each check is a program without a host, which builds its own provider and disposes it (2026-12-25).
    private static ServiceProvider BuildProvider(ServiceCollection services)
        => services.BuildServiceProvider();
#pragma warning restore RS0030

    private static void ConfigureAreas(AzuraCastClientOptions options)
    {
        options.BaseAddress = new Uri(StubAddress);
        options.ApiKey = StubKey;
    }

    /// <summary>
    /// Writes a request, reads a response, reads a polymorphic webhook and a webhook payload through the type information of the JSON context, so the publish reports the warnings of the code that the models reach.
    /// </summary>
    private static bool CheckModels()
    {
        AzuraCastStationPlaylistCreateRequest morning = new() { Name = "Morning" };
        string request = JsonSerializer.Serialize(morning, AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest);
        AzuraCastError? error = JsonSerializer.Deserialize("""{"code":404,"type":"NotFoundException","message":"m","formatted_message":"m","extra_data":{},"success":false}""", AzuraCastJsonContext.Default.AzuraCastError);
        AzuraCastStationWebhook? webhook = JsonSerializer.Deserialize("""{"id":1,"type":"discord","config":{"webhook_url":"https://example.invalid/hook"}}""", AzuraCastJsonContext.Default.AzuraCastStationWebhook);
        AzuraCastNowPlaying payload = AzuraCastWebhookPayload.Parse("""{"station":{"id":1,"name":"Radio","shortcode":"radio","description":"","frontend":"icecast","backend":"liquidsoap","timezone":"UTC","listen_url":"https://radio.example/listen","public_player_url":"https://radio.example/public","playlist_pls_url":"https://radio.example/pls","playlist_m3u_url":"https://radio.example/m3u","is_public":true,"requests_enabled":false,"mounts":[],"remotes":[],"hls_enabled":false,"hls_is_default":false,"hls_listeners":0},"listeners":{"total":0,"unique":0,"current":0},"live":{"is_live":false,"streamer_name":""},"song_history":[],"is_online":true}"""u8);
        bool payloadRejected = false;
        try
        {
            _ = AzuraCastWebhookPayload.Parse("""{"ping":1}"""u8);
        }
        catch (AzuraCastResponseFormatException)
        {
            payloadRejected = true;
        }

        // A request description holds the type information of its body and its answer, so the publish checks the descriptions too.
        AzuraCastTypedRequestDescription<AzuraCastStationPlaylistCreateRequest, AzuraCastStationPlaylist> description = StationsPlaylistsOperations.AddPlaylist;
        AzuraCastStationPlaylistCreateRequest evening = new() { Name = "Evening" };
        string described = JsonSerializer.Serialize(evening, description.BodyTypeInfo!);

        Console.WriteLine(string.Join(' ', request, error?.Code.ToString(CultureInfo.InvariantCulture), webhook is AzuraCastStationWebhookDiscord, description));
        return string.Equals(request, """{"name":"Morning"}""", StringComparison.Ordinal) && error?.Code is 404 && webhook is AzuraCastStationWebhookDiscord && payload.IsOnline && payloadRejected && string.Equals(described, """{"name":"Evening"}""", StringComparison.Ordinal);
    }

    /// <summary>
    /// Serialises models as an application does, with the options of the library and with a context of its own, so the publish reports the warnings of both routes.
    /// </summary>
    private static bool CheckApplicationSerialisation()
    {
        const string Live = """{"is_live":true,"streamer_name":"DJ","broadcast_start":1700000000}""";
        JsonTypeInfo<AzuraCastNowPlayingLive> liveInfo = AzuraCastJson.Options.GetTypeInfo<AzuraCastNowPlayingLive>();
        AzuraCastNowPlayingLive? live = JsonSerializer.Deserialize(Live, liveInfo);
        string written = (live is null) ? string.Empty : JsonSerializer.Serialize(live, liveInfo);

        AzuraCastNowPlayingLive? ownLive = JsonSerializer.Deserialize(Live, ApplicationJsonContext.Default.AzuraCastNowPlayingLive);
        AzuraCastSong? song = JsonSerializer.Deserialize("""{"id":"a","custom_fields":[]}""", ApplicationJsonContext.Default.AzuraCastSong);
        string ownSong = (song is null)
            ? string.Empty
            : JsonSerializer.Serialize(song, ApplicationJsonContext.Default.AzuraCastSong);

        Console.WriteLine(string.Join(' ', written, ownSong));
        return written.Contains("\"broadcast_start\":1700000000", StringComparison.Ordinal) && ownLive?.BroadcastStart == DateTimeOffset.FromUnixTimeSeconds(1_700_000_000) && song?.CustomFields.Count is 0 && ownSong.Contains("\"custom_fields\":{}", StringComparison.Ordinal);
    }

    /// <summary>
    /// Reads and writes the properties that allow several kinds of value: they are unions, which the publish checks for the warnings of the code that reads them by the kind of the JSON token.
    /// The request is written as the body of a call is, which leaves out the weight that was not set.
    /// </summary>
    private static async Task<bool> CheckUnionsAsync()
    {
        AzuraCastStationWaveform? waveform = JsonSerializer.Deserialize("""{"data":[0.5,[1,2.5]]}""", AzuraCastJsonContext.Default.AzuraCastStationWaveform);
        AzuraCastStationMedia? media = JsonSerializer.Deserialize("""{"playlists":[{"id":7},9]}""", AzuraCastJsonContext.Default.AzuraCastStationMedia);
        if (waveform is null || media is null)
            return false;

        AzuraCastStationMediaPlaylistRequest named = new() { Id = 3 };
        AzuraCastStationMediaUpdateRequest request = new() { Playlists = [named, 9] };
        bool read = waveform.Data[0].Value is 0.5 && waveform.Data[1].Value is IReadOnlyList<double> { Count: 2 } && media.Playlists[0].Value is AzuraCastStationMediaPlaylist { Id: 7 } && media.Playlists[1].Value is 9L;
        using JsonContent body = JsonContent.Create(request, AzuraCastJsonContext.AzuraCastStationMediaUpdateRequest);
        string written = await body.ReadAsStringAsync(CancellationToken.None).ConfigureAwait(false);

        Console.WriteLine($"{read} {written}");
        return read && string.Equals(written, """{"playlists":[{"id":3},9]}""", StringComparison.Ordinal);
    }
}
