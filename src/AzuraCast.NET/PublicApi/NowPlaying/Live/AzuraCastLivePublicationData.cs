using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// What AzuraCast publishes for a station on every run of its now-playing worker.
/// </summary>
internal sealed record class AzuraCastLivePublicationData
{
    /// <summary>
    /// Gets the now-playing data of the station as it is, which the library reads into <see cref="AzuraCastNowPlaying"/> only when it is new.
    /// </summary>
    public JsonElement Np { get; init; }

    /// <summary>
    /// Gets the webhook triggers that caused the publication, which are none for a routine one, or <see langword="null"/> when the publication does not name them.
    /// </summary>
    public IReadOnlyList<string>? Triggers { get; init; }

    /// <summary>
    /// Gets the time of the server, or <see langword="null"/> when the publication has none.
    /// </summary>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset? CurrentTime { get; init; }
}
