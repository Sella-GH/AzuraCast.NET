using System;
using System.IO;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The raw bodies of webhook calls are anonymised against a server on the loopback interface and written as fixtures.
/// </summary>
public sealed class PayloadAnonymiserTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("azuracast-recorder-").FullName;
    private readonly string _fixtures;
    private readonly PayloadAnonymiser _anonymiser = new(NullLogger<FixtureRecorder>.Instance);

    public PayloadAnonymiserTests()
        => _fixtures = Path.Join(_directory, "fixtures");

    public void Dispose()
        => Directory.Delete(_directory, recursive: true);

    [Fact]
    public async Task ARawWebhookBodyIsAnonymisedAndWrittenAsTheCallOfAReceiverAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        string payloads = Directory.CreateDirectory(Path.Join(_directory, "payloads")).FullName;
        await File.WriteAllTextAsync(Path.Join(payloads, "song-changed.json"), """{"station":{"name":"Moonlight Radio","listen_url":"https://stream.moonlight-radio.test/radio.mp3"},"is_online":true}""", TestContext.Current.CancellationToken);

        int failures = await _anonymiser.AnonymiseAsync(server.CreateAddress(RecorderServers.Host), RecorderKeys.ApiKey, payloads, _fixtures, TestContext.Current.CancellationToken);

        Assert.Equal(0, failures);
        RecordedFixture fixture = FixtureStore.Read(Path.Join(_fixtures, "song-changed.json"));
        Assert.Equal("POST", fixture.Method);
        Assert.Equal("/hook", fixture.Path);
        Assert.Equal(200, fixture.Status);
        Assert.Contains("Station 1", fixture.Body, StringComparison.Ordinal);
        Assert.Contains("https://azuracast.example/radio.mp3", fixture.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("moonlight", fixture.Body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task AFolderWithoutRawWebhookBodiesFailsAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();

        int failures = await _anonymiser.AnonymiseAsync(server.CreateAddress(RecorderServers.Host), RecorderKeys.ApiKey, Path.Join(_directory, "missing"), _fixtures, TestContext.Current.CancellationToken);

        Assert.Equal(1, failures);
        Assert.Empty(RecorderServers.WrittenFiles(_fixtures));
    }
}
