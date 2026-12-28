using System;
using System.Collections.Generic;

namespace AzuraCast.NET.TestSupport;

/// <summary>
/// What the recorder knows about the server it records from, so the anonymiser can find it in a response.
/// </summary>
public sealed class AnonymisationContext
{
    /// <summary>
    /// Initialises a new instance of the <see cref="AnonymisationContext"/> class.
    /// </summary>
    /// <param name="baseUrl">The base URL of the server.</param>
    /// <param name="apiKey">The API key of the recording, or <see langword="null"/> when there is none.</param>
    /// <param name="knownNames">Literal names collected from the server, each mapped to its placeholder.</param>
    /// <param name="additionalOrigins">Further origins the server writes into its responses, such as a configured public URL that differs from the base URL.</param>
    public AnonymisationContext(Uri baseUrl, string? apiKey, IReadOnlyDictionary<string, string>? knownNames = null, IReadOnlyCollection<Uri>? additionalOrigins = null)
    {
        ArgumentNullException.ThrowIfNull(baseUrl);

        BaseUrl = baseUrl;
        ApiKey = apiKey;
        KnownNames = knownNames ?? new Dictionary<string, string>(StringComparer.Ordinal);
        AdditionalOrigins = additionalOrigins ?? [];
    }

    /// <summary>
    /// Gets the base URL of the server.
    /// </summary>
    public Uri BaseUrl { get; }

    /// <summary>
    /// Gets the API key of the recording, or <see langword="null"/> when there is none.
    /// </summary>
    public string? ApiKey { get; }

    /// <summary>
    /// Gets the further origins the server writes into its responses.
    /// </summary>
    public IReadOnlyCollection<Uri> AdditionalOrigins { get; }

    /// <summary>
    /// Gets the literal names collected from the server, each mapped to its placeholder.
    /// </summary>
    public IReadOnlyDictionary<string, string> KnownNames { get; }
}
