using System;
using System.Collections.Concurrent;
using System.Globalization;
using System.Net.Http;
using System.Threading;

namespace AzuraCast.Api.Http;

/// <summary>
/// Names the resilience pipeline of a request after its origin without revealing the origin.
/// </summary>
/// <remarks>
/// The resilience telemetry puts the key of a pipeline into every log record, and the library's logs never carry a host.
/// The key is therefore a number in the order in which the process first meets an origin, and the same origin always gets the same key, so each origin keeps its own circuit breaker and its own limits.
/// The origin is compared like <see cref="AzuraCastOrigin"/> does, by scheme, host in its IDN form and port.
/// The map holds one entry for each origin and is never trimmed, which is the growth of the pipelines that the resilience package keeps for each key anyway.
/// </remarks>
internal static class AzuraCastPipelineKeys
{
    private const string Prefix = "origin-";
    private const string Unknown = Prefix + "unknown";
    private static readonly ConcurrentDictionary<string, string> Keys = [with(StringComparer.OrdinalIgnoreCase)];
    private static int KeyCount;

    /// <summary>
    /// Gets the key of the pipeline that serves the origin of a request.
    /// </summary>
    /// <param name="request">The request, whose address is absolute once the client has resolved its base address.</param>
    /// <returns>A key such as <c language="text">origin-1</c>, or <c language="text">origin-unknown</c> for a request without an absolute address.</returns>
    public static string Select(HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(request);

        Uri? address = request.RequestUri;
        if (address is not { IsAbsoluteUri: true })
            return Unknown;

        string origin = AzuraCastOrigin.GetKey(address);
        return Keys.GetOrAdd(origin, static _ => string.Create(CultureInfo.InvariantCulture, $"{Prefix}{Interlocked.Increment(ref KeyCount)}"));
    }
}
