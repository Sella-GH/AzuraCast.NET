using System.Collections.Generic;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// A record with a text, a list of texts and a switch that the server answers in another form than their type.
/// </summary>
internal sealed record class StoredSettingsHolder
{
    [JsonConverter(typeof(AzuraCastLenientStringConverter))]
    public string? ChatId { get; init; }

    [JsonConverter(typeof(AzuraCastLenientStringListConverter))]
    public IReadOnlyList<string>? Labels { get; init; }

    [JsonConverter(typeof(AzuraCastLenientBooleanConverter))]
    public bool? SendCoverArt { get; init; }
}
