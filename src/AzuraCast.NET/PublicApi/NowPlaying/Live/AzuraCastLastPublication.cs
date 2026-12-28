using System;
using System.Collections.Generic;

namespace AzuraCast.Api.PublicApi.NowPlaying.Live;

/// <summary>
/// The last publication of a channel, so one that the server repeats after a reconnect is recognised.
/// </summary>
/// <param name="text">The JSON text of the now-playing data.</param>
/// <param name="triggers">The triggers of the publication.</param>
internal sealed class AzuraCastLastPublication(string text, IReadOnlyList<string> triggers)
{
    public bool Matches(string otherText, IReadOnlyList<string> otherTriggers)
        => string.Equals(text, otherText, StringComparison.Ordinal) && triggers.Count == otherTriggers.Count && IsSame(triggers, otherTriggers);

    private static bool IsSame(IReadOnlyList<string> first, IReadOnlyList<string> second)
    {
        for (int index = 0; index < first.Count; index++)
        {
            if (!string.Equals(first[index], second[index], StringComparison.Ordinal))
                return false;
        }

        return true;
    }
}
