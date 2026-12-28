using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.TestSupport;

namespace AzuraCast.NET.Recorder;

/// <summary>
/// Makes a fixture safe to write: checks its name, replaces what names the server and takes a last look at it.
/// </summary>
internal static class FixtureSanitiser
{
    internal static bool IsValidName(string name)
    {
        foreach (char character in name)
        {
            if (!(char.IsAsciiLetterOrDigit(character) || character is '-' or '_'))
                return false;
        }

        return name.Length is > 0;
    }

    /// <summary>
    /// Anonymises a text and adds how often each rule replaced something to <paramref name="counts"/>.
    /// </summary>
    internal static string Anonymise(string text, AnonymisationContext context, Dictionary<string, int> counts)
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise(text, context);
        foreach (KeyValuePair<string, int> count in result.Counts)
        {
            counts[count.Key] = counts.GetValueOrDefault(count.Key) + count.Value;
        }

        return result.Text;
    }

    /// <summary>
    /// A last check before a file is written: nothing of the server may be left.
    /// </summary>
    internal static bool IsUnsafe(RecordedFixture fixture, AnonymisationContext context, string? limitedApiKey = null, IReadOnlyCollection<string>? secrets = null)
    {
        string text = fixture.Path + (fixture.Body ?? string.Empty) + string.Concat(fixture.Headers.Values);
        return (!string.IsNullOrEmpty(context.ApiKey) && text.Contains(context.ApiKey, StringComparison.OrdinalIgnoreCase))
            || (!string.IsNullOrEmpty(limitedApiKey) && text.Contains(limitedApiKey, StringComparison.OrdinalIgnoreCase))
            || (secrets?.Any(secret => secret.Length is > 0 && text.Contains(secret, StringComparison.Ordinal)) is true)
            || text.Contains(context.BaseUrl.Host, StringComparison.OrdinalIgnoreCase)
            || context.AdditionalOrigins.Any(origin => text.Contains(origin.Host, StringComparison.OrdinalIgnoreCase));
    }
}
