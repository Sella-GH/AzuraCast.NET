using System;
using System.Collections.Generic;

using AzuraCast.Api;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A client of the library made by the public factory, whose server is a set of recorded responses, for the tests of the area methods.
/// </summary>
/// <remarks>
/// The retries of the standard pipeline are fast, so a recorded server error does not slow a test down.
/// </remarks>
internal sealed class RecordedAzuraCastClient : IDisposable
{
    /// <summary>
    /// The key that the client sends, which no recorded response holds.
    /// </summary>
    public const string Key = "FAKE-KEY-RECORDED-0001";

    /// <summary>
    /// The name of the header that carries the key.
    /// </summary>
    public const string KeyHeader = "X-API-Key";

    /// <summary>
    /// The address of the recorded server.
    /// </summary>
    public static readonly Uri BaseAddress = new($"https://{ResponseAnonymiser.Host}/");
    private readonly ServiceProvider _provider;

    /// <summary>
    /// Initialises a new instance of the <see cref="RecordedAzuraCastClient"/> class.
    /// </summary>
    /// <param name="fixtures">The recorded responses that the server answers with.</param>
    /// <param name="timeProvider">The clock of the client, or <see langword="null"/> for the system clock.</param>
    public RecordedAzuraCastClient(IEnumerable<RecordedFixture> fixtures, TimeProvider? timeProvider = null)
    {
        ArgumentNullException.ThrowIfNull(fixtures);

        Handler = new RecordedResponseHandler(fixtures);
        ServiceCollection services = [];
        if (timeProvider is not null)
            services.AddSingleton(timeProvider);

        services.AddAzuraCastClientFactory(RootTestKit.Server(Handler));
        _provider = services.BuildServiceProvider();
        Client = _provider.GetRequiredService<IAzuraCastClientFactory>().Create(new AzuraCastConnection(BaseAddress, Key));
    }

    /// <summary>
    /// Gets the recorded server, which lists the requests it received.
    /// </summary>
    public RecordedResponseHandler Handler { get; }

    /// <summary>
    /// Gets the client that calls the recorded server.
    /// </summary>
    public IAzuraCastClient Client { get; }

    /// <summary>
    /// Creates a client whose server answers with fixtures of the fixture folder.
    /// </summary>
    /// <param name="names">The file names of the fixtures, without the extension, such as <c language="text">station-1-playlists</c>.</param>
    /// <returns>The client, which the test disposes.</returns>
    public static RecordedAzuraCastClient FromFixtures(params string[] names)
    {
        ArgumentNullException.ThrowIfNull(names);

        return RecordedKit.Create(names);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _provider.Dispose();
        Handler.Dispose();
    }
}
