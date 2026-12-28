using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// Reads the lists of the server and collects the names and origins that its answers must not keep.
/// </summary>
internal sealed class ContextCollector(ILogger logger)
{
    /// <summary>
    /// The names and origins of the server come from its own lists, before any answer is written.
    /// </summary>
    /// <returns>The names and origins, without those of a list that the server refused, or <see langword="null"/> when a request failed or an answer was not JSON.</returns>
    public async Task<AnonymisationContext?> CollectAsync(HttpClient client, Uri baseUrl, string apiKey, CancellationToken cancellationToken)
    {
        try
        {
            return await ReadListsAsync(client, baseUrl, apiKey, cancellationToken);
        }
        catch (Exception exception) when (RequestSender.IsTransferFailure(exception) || exception is JsonException)
        {
            logger.OperationFailed("collect names", exception.GetType().Name);
            return null;
        }
    }

    private async Task<AnonymisationContext> ReadListsAsync(HttpClient client, Uri baseUrl, string apiKey, CancellationToken cancellationToken)
    {
        Dictionary<string, string> names = [with(StringComparer.Ordinal)];
        List<Uri> origins = [];

        int stationNumber = 0;
        using JsonDocument? stations = await GetJsonAsync(client, "/api/stations", apiKey, cancellationToken);
        if (stations is { RootElement.ValueKind: JsonValueKind.Array })
        {
            foreach (JsonElement station in stations.RootElement.EnumerateArray())
            {
                stationNumber++;
                AddName(names, in station, "name", Format("Station ", stationNumber));
                AddName(names, in station, "shortcode", Format("station_", stationNumber));
                AddOrigin(origins, baseUrl, in station, "listen_url");
                AddOrigin(origins, baseUrl, in station, "public_player_url");
                AddOrigin(origins, baseUrl, in station, "hls_url");
                if (station.TryGetProperty("mounts", out JsonElement mounts) && mounts.ValueKind is JsonValueKind.Array)
                {
                    foreach (JsonElement mount in mounts.EnumerateArray())
                    {
                        AddOrigin(origins, baseUrl, in mount, "url");
                    }
                }
            }
        }

        // The first list leaves out a station that is off or has no public page. Two stations can share a name, but not a short name.
        using JsonDocument? allStations = await GetJsonAsync(client, "/api/admin/stations", apiKey, cancellationToken);
        if (allStations is { RootElement.ValueKind: JsonValueKind.Array })
        {
            foreach (JsonElement station in allStations.RootElement.EnumerateArray().Where(station => station.TryGetProperty("short_name", out JsonElement shortName) && !names.ContainsKey(shortName.ToString())))
            {
                stationNumber++;
                AddName(names, in station, "name", Format("Station ", stationNumber));
                AddName(names, in station, "short_name", Format("station_", stationNumber));
            }
        }

        using JsonDocument? users = await GetJsonAsync(client, "/api/admin/users", apiKey, cancellationToken);
        if (users is { RootElement.ValueKind: JsonValueKind.Array })
        {
            int number = 0;
            foreach (JsonElement user in users.RootElement.EnumerateArray())
            {
                number++;
                AddName(names, in user, "name", Format("User ", number));
            }
        }

        using JsonDocument? settings = await GetJsonAsync(client, "/api/admin/settings", apiKey, cancellationToken);
        if (settings is { RootElement.ValueKind: JsonValueKind.Object })
        {
            JsonElement root = settings.RootElement;
            AddName(names, in root, "instance_name", "Instance name");
            AddOrigin(origins, baseUrl, in root, "base_url");
        }

        logger.Collected(names.Count, origins.Count);
        return new AnonymisationContext(baseUrl, apiKey, names, origins);
    }

    private async Task<JsonDocument?> GetJsonAsync(HttpClient client, string path, string apiKey, CancellationToken cancellationToken)
    {
        RecorderOperation operation = new() { Name = path, Method = "GET", Path = path };
        using HttpRequestMessage request = await RequestSender.CreateRequestAsync(operation, path, apiKey, string.Empty, captured: null, cancellationToken);
        using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
        if (response.StatusCode is >= HttpStatusCode.InternalServerError)
            response.EnsureSuccessStatusCode();

        if (!response.IsSuccessStatusCode)
        {
            int status = Convert.ToInt32(response.StatusCode, CultureInfo.InvariantCulture);
            logger.CollectionSkipped(path, status);
            return null;
        }

        await using Stream stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        return await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
    }

    private static void AddName(Dictionary<string, string> names, in JsonElement element, string property, string placeholder)
    {
        // A very short name would replace parts of other words.
        if (!element.TryGetProperty(property, out JsonElement value) || value.ValueKind is not JsonValueKind.String || value.GetString() is not { Length: >= 3 } name)
            return;

        names.TryAdd(name, placeholder);
    }

    private static void AddOrigin(List<Uri> origins, Uri baseUrl, in JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out JsonElement value)
            || value.ValueKind is not JsonValueKind.String
            || !Uri.TryCreate(value.GetString(), UriKind.Absolute, out Uri? uri)
            || !(uri.Scheme.Equals(Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) || uri.Scheme.Equals(Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            || uri.Authority.Equals(baseUrl.Authority, StringComparison.OrdinalIgnoreCase)
            || origins.Exists(known => known.Authority.Equals(uri.Authority, StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        origins.Add(new Uri(uri.GetLeftPart(UriPartial.Authority)));
    }

    private static string Format(string template, int number)
        => string.Create(CultureInfo.InvariantCulture, $"{template}{number}");
}
