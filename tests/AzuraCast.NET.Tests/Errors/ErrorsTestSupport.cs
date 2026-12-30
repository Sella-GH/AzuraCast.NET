using System;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// What the tests of the errors share: the key of the secret tests and the mapping of one recorded response through a client, the way the send path of the library does.
/// </summary>
internal static class ErrorsTestSupport
{
    /// <summary>
    /// The key that the tests of the secrets put into a request address, and that no message and no log record may hold.
    /// </summary>
    public const string Key = "FAKE-KEY-0123456789";

    /// <summary>
    /// Requires that a text names neither the key of the tests nor the query parameter that carries it.
    /// </summary>
    /// <param name="text">The message, the log text or the exception text.</param>
    public static void AssertNoKey(string text)
    {
        Assert.DoesNotContain(Key, text, StringComparison.Ordinal);
        Assert.DoesNotContain("api_key", text, StringComparison.OrdinalIgnoreCase);
    }

    public static async Task<AzuraCastApiException> MapAsync(RecordedFixture fixture, ILoggerFactory loggerFactory)
        => await MapWithClockAsync(fixture, loggerFactory, TimeProvider.System);

    public static async Task<AzuraCastApiException> MapWithClockAsync(RecordedFixture fixture, ILoggerFactory loggerFactory, TimeProvider timeProvider)
    {
        using RecordedClientHost host = new([fixture]);
        using HttpRequestMessage request = new(new HttpMethod(fixture.Method), RecordedClientHost.RelativeUri(fixture.Path));
        using HttpResponseMessage response = await host.Client.SendAsync(request, TestContext.Current.CancellationToken);

        return await AzuraCastErrorMapper.CreateAsync(response, loggerFactory, timeProvider, TestContext.Current.CancellationToken);
    }
}
