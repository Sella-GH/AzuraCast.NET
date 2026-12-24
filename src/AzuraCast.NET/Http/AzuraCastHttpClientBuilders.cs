using Microsoft.Extensions.DependencyInjection;

namespace AzuraCast.Api.Http;

/// <summary>
/// The two builders of one registration: the client for ordinary calls and the client for uploads and downloads, so a consumer's configuration reaches both.
/// </summary>
internal sealed record class AzuraCastHttpClientBuilders
{
    /// <summary>
    /// The builder of the client for ordinary calls.
    /// </summary>
    public required IHttpClientBuilder Client { get; init; }

    /// <summary>
    /// The builder of the client for uploads and downloads.
    /// </summary>
    public required IHttpClientBuilder Transfer { get; init; }

    /// <summary>
    /// The name of the options of the standard pipeline of the client for ordinary calls.
    /// </summary>
    public required string StandardPipelineName { get; init; }
}
