using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

using AzuraCast.Api;

namespace AzuraCast.NET.Samples.NowPlaying;

[SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by the options binding (2026-12-20).")]
internal sealed class WatchOptions
{
    internal const string SectionName = "Watch";

    /// <summary>
    /// Gets or sets the IDs or short names of the stations, separated by commas.
    /// </summary>
    public string? Stations { get; set; }

    internal bool HasValidStations()
    {
        try
        {
            return ParseStations().Count is > 0;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    internal IReadOnlyList<AzuraCastStationRef> ParseStations()
    {
        List<AzuraCastStationRef> result = [];
        foreach (string station in Stations?.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) ?? [])
        {
            result.Add
            (
                (long.TryParse(station, NumberStyles.None, CultureInfo.InvariantCulture, out long id))
                    ? AzuraCastStationRef.FromInt64(id)
                    : AzuraCastStationRef.FromString(station)
            );
        }

        return result;
    }
}
