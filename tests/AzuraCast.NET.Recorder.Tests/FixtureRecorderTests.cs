using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The recorder against a server on the loopback interface: what it collects, what it writes and what it refuses to write.
/// </summary>
public sealed class FixtureRecorderTests : IDisposable
{
    private readonly string _directory = Directory.CreateTempSubdirectory("azuracast-recorder-").FullName;
    private readonly string _fixtures;
    private readonly FixtureRecorder _recorder = new(NullLogger<FixtureRecorder>.Instance);

    public FixtureRecorderTests()
        => _fixtures = Path.Join(_directory, "fixtures");

    public void Dispose()
        => Directory.Delete(_directory, recursive: true);

    [Fact]
    public async Task TheNamesAndOriginsOfTheServerAreReplacedInTheFixtureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/ping", """{"station":"Moonlight Radio","code":"moonlight","user":"Jane Doe","short":"Al","instance":"Mooncast","listen":"https://stream.moonlight-radio.test/radio.mp3","hls":"https://hls.moonlight-radio.test/live.m3u8","mount":"https://mount.moonlight-radio.test/radio.mp3","panel":"https://panel.moonlight-radio.test"}""");

        int failures = await RecordAsync(server, """[ { "name": "ping", "method": "GET", "path": "/api/ping" } ]""");

        Assert.Equal(0, failures);
        RecordedFixture fixture = FixtureStore.Read(Path.Join(_fixtures, "ping.json"));
        Assert.Equal(200, fixture.Status);
        Assert.Contains("Station 1", fixture.Body, StringComparison.Ordinal);
        Assert.Contains("station_1", fixture.Body, StringComparison.Ordinal);
        Assert.Contains("User 1", fixture.Body, StringComparison.Ordinal);
        Assert.Contains("Instance name", fixture.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("moonlight", fixture.Body, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Jane", fixture.Body, StringComparison.Ordinal);
        Assert.DoesNotContain("Mooncast", fixture.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ANameOfFewerThanThreeCharactersIsNotCollectedAsItWouldReplacePartsOfOtherWordsAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/ping", """{"user":"Al","word":"Alphabet"}""");

        await RecordAsync(server, """[ { "name": "ping", "method": "GET", "path": "/api/ping" } ]""");

        Assert.Contains("Alphabet", FixtureStore.Read(Path.Join(_fixtures, "ping.json")).Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheKeyGoesOnlyIntoTheRequestHeaderAndAnOperationCanOmitItOrSendAWrongOneAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/with", """{"echo":"{key}"}""");
        server.Answer("/api/without", "{}");
        server.Answer("/api/wrong", "{}");

        int failures = await RecordAsync(server, """
            [
              { "name": "with", "method": "GET", "path": "/api/with" },
              { "name": "without", "method": "GET", "path": "/api/without", "noKey": true },
              { "name": "wrong", "method": "GET", "path": "/api/wrong", "wrongKey": true }
            ]
            """);

        Assert.Equal(0, failures);
        Assert.Equal(RecorderKeys.ApiKey, server.KeyOf("/api/with"));
        Assert.True(string.IsNullOrEmpty(server.KeyOf("/api/without")));
        Assert.Matches(RecorderKeys.KeyShape, server.KeyOf("/api/wrong"));
        Assert.NotEqual(RecorderKeys.ApiKey, server.KeyOf("/api/wrong"), StringComparer.Ordinal);
        string written = await File.ReadAllTextAsync(Path.Join(_fixtures, "with.json"), TestContext.Current.CancellationToken);
        Assert.Contains(ResponseAnonymiser.ApiKeyPlaceholder, written, StringComparison.Ordinal);
        Assert.DoesNotContain(RecorderKeys.ApiKey, written, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnOperationWithTheLimitedKeySendsItAndWithoutOneFailsAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/limited", "{}");
        const string Operations = """[ { "name": "limited", "method": "GET", "path": "/api/limited", "limitedKey": true } ]""";

        int withoutKey = await RecordAsync(server, Operations);
        FixtureRecorder recorder = new(NullLogger<FixtureRecorder>.Instance) { LimitedApiKey = RecorderKeys.LimitedApiKey };
        int withKey = await recorder.RecordAsync(server.CreateAddress("localhost"), RecorderKeys.ApiKey, Path.Join(_directory, "operations.json"), _fixtures, TestContext.Current.CancellationToken);

        Assert.Equal(1, withoutKey);
        Assert.Equal(0, withKey);
        Assert.Equal(RecorderKeys.LimitedApiKey, server.KeyOf("/api/limited"));
    }

    [Fact]
    public async Task TheAllowHeaderOfARefusedMethodIsKeptAsync()
    {
        Dictionary<string, string> headers = new(StringComparer.Ordinal) { ["Allow"] = "GET, PUT", ["X-Other"] = "x" };
        using HttpLocalServer server = new(request => (string.Equals(request.Uri.AbsolutePath, "/api/refused", StringComparison.Ordinal))
            ? new HttpLocalResponse() { Status = 405, Headers = headers, Body = "{}"u8.ToArray() }
            : HttpLocalResponse.Json("[]"));

        int failures = await RecordAsync(server, """[ { "name": "refused", "method": "DELETE", "path": "/api/refused" } ]""");

        Assert.Equal(0, failures);
        KeyValuePair<string, string> kept = Assert.Single(FixtureStore.Read(Path.Join(_fixtures, "refused.json")).Headers);
        Assert.Equal("Allow", kept.Key);
        Assert.Equal("GET, PUT", kept.Value);
    }

    [Fact]
    public async Task ACollectionThatTheServerRefusesIsSkippedAndTheOperationsAreStillRecordedAsync()
    {
        using HttpLocalServer server = new(RequestSender.ApiKeyHeader);
        server.Answer("/api/stations", string.Empty, 403);
        server.Answer("/api/ping", """{"ok":true}""");

        int failures = await RecordAsync(server, """[ { "name": "ping", "method": "GET", "path": "/api/ping" } ]""");

        Assert.Equal(0, failures);
        Assert.True(File.Exists(Path.Join(_fixtures, "ping.json")));
    }

    [Fact]
    public async Task TheNamesOfAStationThatOnlyTheAdministrationListsAreReplacedAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/ping", """{"names":["Moonlight Radio","Hidden Radio","hidden_radio","moonlight_two"]}""");

        int failures = await RecordAsync(server, """[ { "name": "ping", "method": "GET", "path": "/api/ping" } ]""");

        Assert.Equal(0, failures);
        Assert.Equal("""{"names":["Station 1","Station 2","station_2","station_3"]}""", FixtureStore.Read(Path.Join(_fixtures, "ping.json")).Body);
    }

    [Theory]
    [InlineData("<html>not json</html>", 200)]
    [InlineData("{}", 500)]
    public async Task ACollectionThatFailsStopsTheRecordingWithoutWritingAFileAsync(string answer, int status)
    {
        using HttpLocalServer server = new(RequestSender.ApiKeyHeader);
        server.Answer("/api/stations", answer, status);
        server.Answer("/api/ping", "{}");

        int failures = await RecordAsync(server, """[ { "name": "ping", "method": "GET", "path": "/api/ping" } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task AServerThatCannotBeReachedStopsTheRecordingAsync()
    {
        HttpLocalServer server = new(RequestSender.ApiKeyHeader);
        server.Dispose();

        int failures = await RecordAsync(server, """[ { "name": "ping", "method": "GET", "path": "/api/ping" } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task AnOperationWithAnInvalidNameIsNotSentAndCountsAsAFailureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/ping", "{}");

        int failures = await RecordAsync(server, """[ { "name": "../escape", "method": "GET", "path": "/api/ping" } ]""");

        Assert.Equal(1, failures);
        Assert.Throws<KeyNotFoundException>(() => server.KeyOf("/api/ping"));
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task AMissingOrEmptyOperationsListCountsAsAFailureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();

        string missing = Path.Join(_directory, "missing.json");
        int failures = await _recorder.RecordAsync(server.CreateAddress("localhost"), RecorderKeys.ApiKey, missing, _fixtures, TestContext.Current.CancellationToken);
        int empty = await RecordAsync(server, "[]");

        Assert.Equal(1, failures);
        Assert.Equal(1, empty);
    }

    [Fact]
    public async Task ARequestBodyIsReadFromTheFileNextToTheOperationsListAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/put", """{"saved":true}""");
        await File.WriteAllTextAsync(Path.Join(_directory, "body.json"), """{"name":"x"}""", TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """[ { "name": "put", "method": "PUT", "path": "/api/put", "bodyFile": "body.json" } ]""");

        Assert.Equal(0, failures);
        Assert.Equal(["put.json"], WrittenFixtures());
    }

    [Fact]
    public async Task AValueThatAnOperationCapturedFillsThePathOfTheNextOneAndTheFixtureKeepsTheRealPathAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/things", """{"id":7,"items":[{"uid":"a b"}],"links":{"self":"https://panel.example/api/queue/12"}}""");
        server.Answer("/api/thing/7", """{"ok":true}""");
        server.Answer("/api/queue/12", """{"ok":true}""");
        server.Answer("/api/item/a%20b", """{"ok":true}""");

        int failures = await RecordAsync(server, """
            [
              { "name": "create", "method": "POST", "path": "/api/things", "capture": { "thing": "id", "item": "items.0.uid", "queue": "links.self#last" } },
              { "name": "read", "method": "GET", "path": "/api/thing/{thing}" },
              { "name": "queue", "method": "GET", "path": "/api/queue/{queue}" },
              { "name": "item", "method": "GET", "path": "/api/item/{item}" }
            ]
            """);

        Assert.Equal(0, failures);
        Assert.Equal("/api/thing/7", FixtureStore.Read(Path.Join(_fixtures, "read.json")).Path);
        Assert.Equal("/api/queue/12", FixtureStore.Read(Path.Join(_fixtures, "queue.json")).Path);
        Assert.Equal("/api/item/a%20b", FixtureStore.Read(Path.Join(_fixtures, "item.json")).Path);
    }

    [Fact]
    public async Task APathThatNamesAValueNobodyCapturedIsNotSentAndCountsAsAFailureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/thing/{thing}", "{}");

        int failures = await RecordAsync(server, """[ { "name": "read", "method": "GET", "path": "/api/thing/{thing}" } ]""");

        Assert.Equal(1, failures);
        Assert.Throws<KeyNotFoundException>(() => server.KeyOf("/api/thing/{thing}"));
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task ACaptureThatTheAnswerCannotFillCountsAsAFailureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/things", """{"id":7}""");

        int failures = await RecordAsync(server, """[ { "name": "create", "method": "POST", "path": "/api/things", "capture": { "thing": "missing.0" } } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task ASetupOperationIsSentAndCapturedButWritesNoFixtureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/things", """{"id":7}""");
        server.Answer("/api/thing/7", """{"ok":true}""");

        int failures = await RecordAsync(server, """
            [
              { "name": "create", "method": "POST", "path": "/api/things", "capture": { "thing": "id" }, "setup": true },
              { "name": "read", "method": "GET", "path": "/api/thing/{thing}" }
            ]
            """);

        Assert.Equal(0, failures);
        Assert.Equal(["read.json"], WrittenFixtures());
    }

    [Fact]
    public async Task ACaptureWithARegularExpressionTakesItsFirstGroupFromTheTextAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/next", """{"logs":[{"context":{"annotation":"sq_id=\"513\",title=\"x\""}}]}""");
        server.Answer("/api/queue/513", """{"ok":true}""");

        int failures = await RecordAsync(server, """
            [
              { "name": "next", "method": "PUT", "path": "/api/next", "capture": { "queue": "logs.0.context.annotation~sq_id=\"(\\d+)\"" }, "setup": true },
              { "name": "queue", "method": "GET", "path": "/api/queue/{queue}" }
            ]
            """);

        Assert.Equal(0, failures);
        Assert.Equal("/api/queue/513", FixtureStore.Read(Path.Join(_fixtures, "queue.json")).Path);
    }

    [Fact]
    public async Task ACapturedNameInARequestBodyIsSentWithItsRealValueAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/roles", """{"id":7}""");
        server.Answer("/api/users", """{"saved":true}""");
        await File.WriteAllTextAsync(Path.Join(_directory, "user.json"), """{"roles":[{role}],"other":"{unknown}"}""", TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """
            [
              { "name": "role", "method": "POST", "path": "/api/roles", "capture": { "role": "id" }, "canonical": { "role": "42" }, "setup": true },
              { "name": "user", "method": "POST", "path": "/api/users", "bodyFile": "user.json" }
            ]
            """);

        Assert.Equal(0, failures);
        HttpSeenRequest userRequest = server.Seen.Single(static request => string.Equals(request.Uri.AbsolutePath, "/api/users", StringComparison.Ordinal));
        Assert.Equal("""{"roles":[7],"other":"{unknown}"}""", Encoding.UTF8.GetString(userRequest.Body));
    }

    [Fact]
    public async Task TheNamesAreCollectedAgainAfterASetupOperationAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/things", """{"id":7}""");
        server.Answer("/api/thing", """{"ok":true}""");

        int failures = await RecordAsync(server, """
            [
              { "name": "first", "method": "GET", "path": "/api/thing" },
              { "name": "create", "method": "POST", "path": "/api/things", "setup": true },
              { "name": "cleanup", "method": "POST", "path": "/api/things", "setup": true },
              { "name": "second", "method": "GET", "path": "/api/thing" },
              { "name": "third", "method": "GET", "path": "/api/thing" }
            ]
            """);

        Assert.Equal(0, failures);
        Assert.Equal(2, server.Seen.Count(static request => string.Equals(request.Uri.AbsolutePath, "/api/admin/users", StringComparison.Ordinal)));
    }

    [Fact]
    public async Task AnUploadIsSentAsAMultipartFormWithTheFileNameAndThePartNameAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/upload", """{"saved":true}""");
        await File.WriteAllTextAsync(Path.Join(_directory, "song.mp3"), "ID3-bytes", TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """
            [
              { "name": "default-part", "method": "POST", "path": "/api/upload", "uploadFile": "song.mp3" },
              { "name": "named-part", "method": "POST", "path": "/api/upload", "uploadFile": "song.mp3", "uploadField": "playlist_file" }
            ]
            """);

        Assert.Equal(0, failures);
        HttpSeenRequest request = server.RequestOf("/api/upload");
        string body = Encoding.UTF8.GetString(request.Body);
        Assert.StartsWith(MediaTypeNames.Multipart.FormData, request.Header("Content-Type"), StringComparison.Ordinal);
        Assert.Contains("name=playlist_file", body, StringComparison.Ordinal);
        Assert.Contains("filename=song.mp3", body, StringComparison.Ordinal);
        Assert.Contains("ID3-bytes", body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ADelayedOperationIsSentAfterTheWaitAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/slow", "{}");

        string file = Path.Join(_directory, "operations.json");
        await File.WriteAllTextAsync(file, """[ { "name": "slow", "method": "GET", "path": "/api/slow", "delaySeconds": 1 } ]""", TestContext.Current.CancellationToken);
        FakeTimerClock mockClock = new();
        FixtureRecorder recorder = new(NullLogger<FixtureRecorder>.Instance) { Clock = mockClock };

        Task<int> recording = recorder.RecordAsync(server.CreateAddress("localhost"), RecorderKeys.ApiKey, file, _fixtures, TestContext.Current.CancellationToken);
        TimeSpan delay = await mockClock.FirstTimer.WaitAsync(TimeSpan.FromMinutes(1), TimeProvider.System, TestContext.Current.CancellationToken);
        mockClock.Advance(delay - TimeSpan.FromMilliseconds(1));
        Assert.DoesNotContain(server.Seen, static request => string.Equals(request.Uri.AbsolutePath, "/api/slow", StringComparison.Ordinal));
        mockClock.Advance(TimeSpan.FromMilliseconds(1));
        int failures = await recording;

        Assert.Equal(TimeSpan.FromSeconds(1), delay);
        Assert.Equal(0, failures);
        Assert.Equal(["slow.json"], WrittenFixtures());
    }

    [Fact]
    public async Task AnOperationThatWaitsForAValueIsSentOnceWhenTheAnswerShowsItAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/queue", """[{"sent_to_autodj":true}]""");

        int failures = await RecordAsync(server, """[ { "name": "queue", "method": "GET", "path": "/api/queue", "waitFor": "0.sent_to_autodj=true" } ]""");

        Assert.Equal(0, failures);
        Assert.Equal(1, server.Seen.Count(static request => string.Equals(request.Uri.AbsolutePath, "/api/queue", StringComparison.Ordinal)));
        Assert.Equal(["queue.json"], WrittenFixtures());
    }

    [Fact]
    public async Task AnOperationWithABodyAndAnUploadIsNotSentAndCountsAsAFailureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/upload", "{}");

        int failures = await RecordAsync(server, """[ { "name": "both", "method": "POST", "path": "/api/upload", "bodyFile": "a.json", "uploadFile": "b.bin" } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task AFixedValueReplacesTheRealIdInThePathAndInTheContextsOfTheAnswerOnlyAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/things", """{"id":7}""");
        server.Answer("/api/thing/7", """{"id":7,"thing_id":7,"weight":7,"links":{"self":"https://panel.example/api/thing/7"}}""");

        int failures = await RecordAsync(server, """
            [
              { "name": "create", "method": "POST", "path": "/api/things", "capture": { "thing": "id" }, "canonical": { "thing": "42" }, "setup": true },
              { "name": "read", "method": "GET", "path": "/api/thing/{thing}", "rewrite": { "thing": ["id", "thing_id", "thing"] } }
            ]
            """);

        Assert.Equal(0, failures);
        RecordedFixture fixture = FixtureStore.Read(Path.Join(_fixtures, "read.json"));
        Assert.Equal("/api/thing/42", fixture.Path);
        Assert.Equal("""{"id":42,"thing_id":42,"weight":7,"links":{"self":"https://panel.example/api/thing/42"}}""", fixture.Body);
        Assert.Equal("/api/thing/7", server.Seen[^1].Uri.PathAndQuery);
    }

    [Fact]
    public async Task ACapturedValueWithoutAFixedValueKeepsItsRealValueInThePathAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/things", """{"id":7}""");
        server.Answer("/api/thing/7", """{"id":7}""");

        await RecordAsync(server, """
            [
              { "name": "create", "method": "POST", "path": "/api/things", "capture": { "thing": "id" }, "setup": true },
              { "name": "read", "method": "GET", "path": "/api/thing/{thing}" }
            ]
            """);

        RecordedFixture fixture = FixtureStore.Read(Path.Join(_fixtures, "read.json"));
        Assert.Equal("/api/thing/7", fixture.Path);
        Assert.Equal("""{"id":7}""", fixture.Body);
    }

    [Fact]
    public async Task AFixedValueForANameThatTheOperationDoesNotCaptureCountsAsAFailureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/things", """{"id":7}""");

        int failures = await RecordAsync(server, """[ { "name": "create", "method": "POST", "path": "/api/things", "capture": { "thing": "id" }, "canonical": { "other": "42" } } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task ARewriteOfANameWithoutAFixedValueCountsAsAFailureAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/thing", """{"id":7}""");

        int failures = await RecordAsync(server, """[ { "name": "read", "method": "GET", "path": "/api/thing", "rewrite": { "thing": ["id"] } } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task ACaptureOfTheLimitedKeyIsSentByTheOperationsWithTheLimitedKeyAndNeverWrittenAsync()
    {
        const string NewKey = "0123456789abcdef:0123456789abcdef0123456789abcdef";
        using HttpLocalServer server = new(static request => request.Uri.AbsolutePath switch
        {
            "/login" => HttpLocalResponse.Redirect(new Uri("http://localhost/dashboard")),
            "/profile" => new HttpLocalResponse() { ContentType = MediaTypeNames.Text.Html, Body = Encoding.UTF8.GetBytes("""<script>var x = {"apiCsrf":"csrf-token"};</script>""") },
            "/api/stations" => HttpLocalResponse.Json(RecorderServers.Stations),
            "/api/admin/stations" => HttpLocalResponse.Json(RecorderServers.AdminStations),
            "/api/admin/users" => HttpLocalResponse.Json(RecorderServers.Users),
            "/api/admin/settings" => HttpLocalResponse.Json(RecorderServers.Settings),
            "/api/keys" => HttpLocalResponse.Json($$"""{"id":"0123456789abcdef","key":"{{NewKey}}"}"""),
            _ => HttpLocalResponse.Json("""{"denied":true}""")
        });
        await File.WriteAllTextAsync(Path.Join(_directory, "login.json"), """{"username":"limited@example.com","password":"not-a-secret"}""", TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """
            [
              { "name": "key", "method": "POST", "path": "/api/keys", "loginFile": "login.json", "capture": { "limitedKey": "key" }, "setup": true },
              { "name": "denied", "method": "GET", "path": "/api/denied", "limitedKey": true }
            ]
            """);

        Assert.Equal(0, failures);
        HttpSeenRequest keyRequest = server.Seen.Single(static request => string.Equals(request.Uri.AbsolutePath, "/api/keys", StringComparison.Ordinal));
        Assert.Equal("csrf-token", keyRequest.Header(WebSession.CsrfHeader));
        Assert.Null(keyRequest.Header(RequestSender.ApiKeyHeader));
        Assert.Equal(NewKey, server.Seen.Single(static request => string.Equals(request.Uri.AbsolutePath, "/api/denied", StringComparison.Ordinal)).Header(RequestSender.ApiKeyHeader));
        Assert.Equal(["denied.json"], WrittenFixtures());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ALoginThatTheServerRefusesCountsAsAFailureAsync(bool redirects)
    {
        using HttpLocalServer server = new(request => request.Uri.AbsolutePath switch
        {
            "/api/stations" => HttpLocalResponse.Json(RecorderServers.Stations),
            "/api/admin/stations" => HttpLocalResponse.Json(RecorderServers.AdminStations),
            "/api/admin/users" => HttpLocalResponse.Json(RecorderServers.Users),
            "/api/admin/settings" => HttpLocalResponse.Json(RecorderServers.Settings),
            "/login" or "/profile" when redirects => HttpLocalResponse.Redirect(new Uri("http://localhost/login")),
            _ => new HttpLocalResponse() { Status = 200, ContentType = MediaTypeNames.Text.Html }
        });
        await File.WriteAllTextAsync(Path.Join(_directory, "login.json"), """{"username":"limited@example.com","password":"wrong"}""", TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """[ { "name": "key", "method": "POST", "path": "/api/keys", "loginFile": "login.json", "capture": { "limitedKey": "key" } } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task ThePasswordsOfTheRunFillTheBodiesAndTheLoginFilesAndAreNewForEveryRunAsync()
    {
        (string firstUser, string firstLogin, string firstStreamer) = await RecordWithPasswordsAsync();
        (string secondUser, _, string secondStreamer) = await RecordWithPasswordsAsync();

        Assert.Equal(RunSecrets.PasswordLength, firstUser.Length);
        Assert.Equal(RunSecrets.PasswordLength, firstStreamer.Length);
        Assert.Equal(firstUser, firstLogin);
        Assert.NotEqual(firstUser, firstStreamer, StringComparer.Ordinal);
        Assert.NotEqual(firstUser, secondUser, StringComparer.Ordinal);
        Assert.NotEqual(firstStreamer, secondStreamer, StringComparer.Ordinal);
    }

    [Fact]
    public async Task AFixtureThatHoldsAPasswordOfTheRunIsNotWrittenAsync()
    {
        using HttpLocalServer server = new(static request => request.Uri.AbsolutePath switch
        {
            "/api/stations" => HttpLocalResponse.Json(RecorderServers.Stations),
            "/api/admin/stations" => HttpLocalResponse.Json(RecorderServers.AdminStations),
            "/api/admin/users" => HttpLocalResponse.Json(RecorderServers.Users),
            "/api/admin/settings" => HttpLocalResponse.Json(RecorderServers.Settings),
            _ => new HttpLocalResponse() { Body = request.Body }
        });
        await File.WriteAllTextAsync(Path.Join(_directory, "user.json"), """{"word":"{userPassword}"}""", TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """[ { "name": "echo", "method": "POST", "path": "/api/echo", "bodyFile": "user.json" } ]""");

        Assert.Equal(1, failures);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task NoLogMessageCarriesAPasswordOfTheRunAsync()
    {
        FakeLogger<FixtureRecorder> mockLogger = new();
        FixtureRecorder recorder = new(mockLogger);
        using HttpLocalServer server = new(static request => request.Uri.AbsolutePath switch
        {
            "/api/stations" => HttpLocalResponse.Json(RecorderServers.Stations),
            "/api/admin/stations" => HttpLocalResponse.Json(RecorderServers.AdminStations),
            "/api/admin/users" => HttpLocalResponse.Json(RecorderServers.Users),
            "/api/admin/settings" => HttpLocalResponse.Json(RecorderServers.Settings),
            "/api/echo" => new HttpLocalResponse() { Body = request.Body },
            _ => new HttpLocalResponse() { Status = 200, ContentType = MediaTypeNames.Text.Html }
        });
        await File.WriteAllTextAsync(Path.Join(_directory, "user.json"), """{"password":"{userPassword}","streamer":"{streamerPassword}"}""", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Join(_directory, "login.json"), """{"username":"limited@example.com","password":"{userPassword}"}""", TestContext.Current.CancellationToken);
        const string Operations = """
            [
              { "name": "echo", "method": "POST", "path": "/api/echo", "bodyFile": "user.json" },
              { "name": "key", "method": "POST", "path": "/api/keys", "loginFile": "login.json", "capture": { "limitedKey": "key" } }
            ]
            """;
        string file = Path.Join(_directory, "operations.json");
        await File.WriteAllTextAsync(file, Operations, TestContext.Current.CancellationToken);

        int failures = await recorder.RecordAsync(server.CreateAddress("localhost"), RecorderKeys.ApiKey, file, _fixtures, TestContext.Current.CancellationToken);

        Assert.Equal(2, failures);
        string echoed = Encoding.UTF8.GetString(server.Seen.Single(static request => string.Equals(request.Uri.AbsolutePath, "/api/echo", StringComparison.Ordinal)).Body);
        using JsonDocument sent = JsonDocument.Parse(echoed);
        string userPassword = sent.RootElement.GetProperty("password").GetString()!;
        string streamerPassword = sent.RootElement.GetProperty("streamer").GetString()!;
        string[] messages = [.. mockLogger.Collector.GetSnapshot().Select(static record => record.Message + record.Exception)];
        Assert.NotEmpty(messages);
        Assert.All(messages, message =>
        {
            Assert.DoesNotContain(userPassword, message, StringComparison.Ordinal);
            Assert.DoesNotContain(streamerPassword, message, StringComparison.Ordinal);
        });
    }

    private async Task<(string User, string Login, string Streamer)> RecordWithPasswordsAsync()
    {
        using HttpLocalServer server = new(static request => request.Uri.AbsolutePath switch
        {
            "/login" => HttpLocalResponse.Redirect(new Uri("http://localhost/dashboard")),
            "/profile" => new HttpLocalResponse() { ContentType = MediaTypeNames.Text.Html, Body = Encoding.UTF8.GetBytes("""<script>var x = {"apiCsrf":"csrf-token"};</script>""") },
            "/api/stations" => HttpLocalResponse.Json(RecorderServers.Stations),
            "/api/admin/stations" => HttpLocalResponse.Json(RecorderServers.AdminStations),
            "/api/admin/users" => HttpLocalResponse.Json(RecorderServers.Users),
            "/api/admin/settings" => HttpLocalResponse.Json(RecorderServers.Settings),
            "/api/keys" => HttpLocalResponse.Json("""{"key":"0123456789abcdef:0123456789abcdef0123456789abcdef"}"""),
            _ => HttpLocalResponse.Json("{}")
        });
        await File.WriteAllTextAsync(Path.Join(_directory, "user.json"), """{"new_password":"{userPassword}","dj":"{streamerPassword}"}""", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Join(_directory, "login.json"), """{"username":"limited@example.com","password":"{userPassword}"}""", TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """
            [
              { "name": "user", "method": "POST", "path": "/api/users", "bodyFile": "user.json", "setup": true },
              { "name": "key", "method": "POST", "path": "/api/keys", "loginFile": "login.json", "capture": { "limitedKey": "key" }, "setup": true }
            ]
            """);

        Assert.Equal(0, failures);
        using JsonDocument body = JsonDocument.Parse(server.Seen.Single(static request => string.Equals(request.Uri.AbsolutePath, "/api/users", StringComparison.Ordinal)).Body);
        string form = Encoding.UTF8.GetString(server.Seen.Single(static request => string.Equals(request.Uri.AbsolutePath, "/login", StringComparison.Ordinal)).Body);
        string userPassword = body.RootElement.GetProperty("new_password").GetString()!;
        string loginPassword = Uri.UnescapeDataString(form[(form.IndexOf("password=", StringComparison.Ordinal) + "password=".Length)..]);
        return (userPassword, loginPassword, body.RootElement.GetProperty("dj").GetString()!);
    }

    [Fact]
    public async Task ASourceStreamsTheFileToTheDjPortWithTheLoginOfTheStreamerAndWritesNoFixtureAsync()
    {
        using HttpLocalServer dj = new(RequestSender.ApiKeyHeader);
        dj.Answer("/", "ok");
        using HttpLocalServer server = RecorderServers.WithCollections();
        server.Answer("/api/station", string.Create(CultureInfo.InvariantCulture, $$"""{"dj_port":{{dj.Port}}}"""));
        await File.WriteAllBytesAsync(Path.Join(_directory, "tone.mp3"), [1, 2, 3, 4], TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """
            [
              { "name": "port", "method": "GET", "path": "/api/station", "capture": { "djPort": "dj_port" }, "setup": true },
              { "name": "session", "method": "PUT", "path": "/", "source": { "port": "{djPort}", "username": "dj", "password": "secret", "file": "tone.mp3" }, "setup": true }
            ]
            """);

        Assert.Equal(0, failures);
        HttpSeenRequest request = dj.RequestOf("/");
        Assert.Equal(HttpMethod.Put, request.Method);
        Assert.Equal("Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes("dj:secret")), request.Header("Authorization"));
        Assert.Equal(new byte[] { 1, 2, 3, 4 }, request.Body);
        Assert.Empty(WrittenFixtures());
    }

    [Fact]
    public async Task ASourceWithAPortThatNoOperationCapturedFailsAsync()
    {
        using HttpLocalServer server = RecorderServers.WithCollections();
        await File.WriteAllBytesAsync(Path.Join(_directory, "tone.mp3"), [1], TestContext.Current.CancellationToken);

        int failures = await RecordAsync(server, """[ { "name": "session", "method": "PUT", "path": "/", "source": { "port": "{djPort}", "username": "dj", "password": "secret", "file": "tone.mp3" }, "setup": true } ]""");

        Assert.Equal(1, failures);
    }

    private string[] WrittenFixtures()
        => RecorderServers.WrittenFiles(_fixtures);

    private async Task<int> RecordAsync(HttpLocalServer server, string operations)
    {
        string file = Path.Join(_directory, "operations.json");
        await File.WriteAllTextAsync(file, operations, TestContext.Current.CancellationToken);
        return await _recorder.RecordAsync(server.CreateAddress("localhost"), RecorderKeys.ApiKey, file, _fixtures, TestContext.Current.CancellationToken);
    }
}
