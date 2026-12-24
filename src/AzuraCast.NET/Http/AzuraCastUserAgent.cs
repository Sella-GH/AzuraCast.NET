using System.Net.Http.Headers;

namespace AzuraCast.Api.Http;

/// <summary>
/// The user agent of every request of the library: <c language="text">AzuraCast.NET/&lt;version&gt;</c>, never <c language="text">curl</c>, because AzuraCast answers a curl user agent with plain text instead of JSON.
/// </summary>
internal static class AzuraCastUserAgent
{
    private const string ProductName = "AzuraCast.NET";

    /// <summary>
    /// Gets the user agent header value.
    /// </summary>
    public static ProductInfoHeaderValue Value { get; } = new(ProductName, AzuraCastVersion.Value);
}
