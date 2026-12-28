using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.Api.Errors;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Account;

/// <summary>
/// The two calls of a passkey registration, which the session of the server ties together through a cookie that the library carries and never keeps.
/// </summary>
public sealed class AccountPasskeyRegistrationTests
{
    private const string Register = "/api/frontend/account/webauthn/register";
    private const string Session = "FAKE0SESSION0VALUE0001";
    private const string Cookie = $"app_session={Session}";
    private const string SetCookie = $"{Cookie}; Path=/; Expires=Thu, 24-Dec-2026 22:00:00 GMT; Max-Age=43200; HttpOnly; SameSite=Lax";
    private const string CookieHeader = "Cookie";
    private const string SetCookieHeader = "Set-Cookie";
    private const string EchoHeader = "X-Debug";

    public static TheoryData<string> AnswersWithTheCookie
        => [
            $"other=OTHER; Path=/\n{SetCookie}",
            $"app_session=OLD\n{SetCookie}\nother=OTHER",
            $"{SetCookie}\nAPP_SESSION=OTHER\napp_session_id=OTHER",
            $" app_session = {Session} ; HttpOnly"
        ];

    public static TheoryData<string> AnswersWithoutTheCookie
        => [
            string.Empty,
            "other=1; Path=/",
            "app_session",
            "app_session=",
            "app_session=; Path=/; Max-Age=0",
            "app_session=two words",
            "app_session=\"quoted\""
        ];

    public static TheoryData<string> RefusedSessions
        => [string.Empty, " ", "two words", "a\tb", "a\r\nb", "a;b", "a,b", """a"b""", """a\b""", "a\u007fb", "a\u00e9b"];

    public static TheoryData<HttpStatusCode, string, string> EchoingAnswers
        => new()
        {
            { HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, $$"""{"code":500,"type":"{{Session}}","message":"No challenge for {{Session}}.","success":false}""" },
            { HttpStatusCode.InternalServerError, MediaTypeNames.Text.Html, $"<p>{CookieHeader}: {Cookie}</p>" },
            { HttpStatusCode.OK, MediaTypeNames.Text.Html, $"<p>{CookieHeader}: {Cookie}</p>" },
            { HttpStatusCode.OK, MediaTypeNames.Application.Json, $$"""{"success":false,"message":"No challenge for {{Session}}.","formatted_message":"No."}""" }
        };

    [Fact]
    public async Task GetPasskeyRegistrationReadsTheOptionsAndTheSessionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], CreateRecordedRegistration(SetCookie));

        AzuraCastPasskeyRegistration registration = await recorded.Client.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Get, Register);
        CallAssert.AssertSentKey(sent);
        Assert.False(sent.Headers.ContainsKey(CookieHeader));
        Assert.True(registration.Options.PublicKey.ContainsKey("rp"));
        Assert.Equal(Session, registration.Session);
    }

    [Theory]
    [MemberData(nameof(AnswersWithTheCookie))]
    public async Task TheSessionIsTheLastCookieOfItsNameAmongTheOthersAsync(string headers)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(_ => CreateRegistrationAnswer(headers.Split('\n')));
        await using ServiceProvider provider = CreateProvider(stubServer);

        AzuraCastPasskeyRegistration registration = await CreateClient(provider).Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);

        Assert.Equal(Session, registration.Session);
    }

    [Theory]
    [MemberData(nameof(AnswersWithoutTheCookie))]
    public async Task AnAnswerWithoutTheCookieIsAFormatFailureAsync(string cookie)
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], CreateRecordedRegistration(cookie));

        AzuraCastResponseFormatException exception = await Assert.ThrowsAsync<AzuraCastResponseFormatException>(async () => await recorded.Client.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken));

        Assert.Equal($"GET {Register} answered 200 without a usable cookie app_session.", exception.Message);
        Assert.Equal(HttpMethod.Get, exception.Method);
        Assert.Equal(Register, exception.RequestPath);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Null(exception.ResponseExcerpt);
        Assert.Null(exception.InnerException);
    }

    [Fact]
    public async Task RegisterPasskeySendsTheSessionTheNameAndTheAnswerOfTheAuthenticatorAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedKit.Status("PUT", Register));

        await recorded.Client.Account.RegisterPasskeyAsync(Session, CreateRequest(), TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, Register);
        CallAssert.AssertSentKey(sent);
        Assert.Equal(Cookie, Assert.Single(sent.Headers[CookieHeader]));
        Assert.Contains("\"name\":\"Test passkey\"", sent.Body, StringComparison.Ordinal);
        Assert.Contains("\"clientDataJSON\":\"Y2xpZW50\"", sent.Body, StringComparison.Ordinal);
        Assert.Contains("\"attestationObject\":\"YXR0ZXN0\"", sent.Body, StringComparison.Ordinal);
        Assert.DoesNotContain(Session, sent.Body, StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheCookieGoesWithTheRegistrationAloneAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create(["account-passkeys"], CreateRecordedRegistration(SetCookie), RecordedKit.Status("PUT", Register));

        AzuraCastPasskeyRegistration registration = await recorded.Client.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);
        await recorded.Client.Account.RegisterPasskeyAsync(registration.Session, CreateRequest(), TestContext.Current.CancellationToken);
        await recorded.Client.Account.ListPasskeysAsync(TestContext.Current.CancellationToken);

        IReadOnlyList<RecordedRequest> sent = recorded.Handler.ReceivedRequests();
        Assert.Equal(3, sent.Count);
        Assert.False(sent[0].Headers.ContainsKey(CookieHeader));
        Assert.Equal(Cookie, Assert.Single(sent[1].Headers[CookieHeader]));
        Assert.False(sent[2].Headers.ContainsKey(CookieHeader));
    }

    [Theory]
    [MemberData(nameof(RefusedSessions))]
    public async Task ASessionThatACookieCannotHoldIsRefusedBeforeAnythingIsSentAsync(string session)
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([]);

        await CallAssert.RejectsStringAsync(recorded, nameof(session), session, async value => await recorded.Client.Account.RegisterPasskeyAsync(value, CreateRequest(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ASessionThatIsNullIsRefusedBeforeAnythingIsSentAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([]);

        await CallAssert.RejectsNullAsync(recorded, "session", async () => await recorded.Client.Account.RegisterPasskeyAsync(NullArgument.Of<string>(), CreateRequest(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task TheExceptionOfARefusedSessionDoesNotCarryItAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([]);

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await recorded.Client.Account.RegisterPasskeyAsync($"{Session};", CreateRequest(), TestContext.Current.CancellationToken));

        Assert.DoesNotContain(Session, exception.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void TheTextOfARegistrationHidesTheSession()
    {
        AzuraCastAccountWebAuthnRegistration options = new() { PublicKey = new Dictionary<string, JsonElement>(StringComparer.Ordinal) };
        AzuraCastPasskeyRegistration registration = new() { Options = options, Session = Session };

        string text = registration.ToString();

        Assert.Contains("Session = hidden", text, StringComparison.Ordinal);
        Assert.DoesNotContain(Session, text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task NoRecordOfAnyLevelCarriesTheSessionWhileTheSwitchIsOffAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(Answer);
        await using ServiceProvider provider = CreateProvider(stubServer, LogLevel.Trace);
        IAzuraCastClient client = CreateClient(provider);

        AzuraCastPasskeyRegistration registration = await client.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);
        await client.Account.RegisterPasskeyAsync(registration.Session, CreateRequest(), TestContext.Current.CancellationToken);

        FakeLogCollector logs = provider.GetFakeLogCollector();
        int checkedRecords = LoggingTestKit.AssertRecords(logs, static _ => true, static text => Assert.DoesNotContain(Session, text ?? string.Empty, StringComparison.Ordinal));
        Assert.True(checkedRecords is > 0);
        Assert.Contains($"{CookieHeader}: ***", LoggingTestKit.State(LoggingTestKit.WithId(logs, 3000)[1], "Headers"), StringComparison.Ordinal);
        Assert.Contains($"{SetCookieHeader}: ***", LoggingTestKit.State(LoggingTestKit.WithId(logs, 3001)[0], "Headers"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task NoRecordCarriesASessionThatTheServerRepeatsInAnotherHeaderAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(static _ => CreateEchoingAnswer());
        await using ServiceProvider provider = CreateProvider(stubServer, LogLevel.Trace);

        await CreateClient(provider).Account.RegisterPasskeyAsync(Session, CreateRequest(), TestContext.Current.CancellationToken);

        FakeLogCollector logs = provider.GetFakeLogCollector();
        LoggingTestKit.AssertRecords(logs, static _ => true, static text => Assert.DoesNotContain(Session, text ?? string.Empty, StringComparison.Ordinal));
        Assert.Contains($"{EchoHeader}: app_session=***", LoggingTestKit.State(Assert.Single(LoggingTestKit.WithId(logs, 3001)), "Headers"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task TheTraceRecordsCarryTheSessionWhileTheSwitchIsOnAsync()
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(Answer);
        await using ServiceProvider provider = CreateProvider(stubServer, LogLevel.Trace);
        AzuraCastSharedClientOptions options = new() { LogSensitiveData = true };
        IAzuraCastClient client = provider.GetRequiredService<IAzuraCastClientFactory>().Create(HttpTestHost.CreateConnection(), options);

        AzuraCastPasskeyRegistration registration = await client.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);
        await client.Account.RegisterPasskeyAsync(registration.Session, CreateRequest(), TestContext.Current.CancellationToken);

        FakeLogCollector logs = provider.GetFakeLogCollector();
        Assert.Contains($"{CookieHeader}: {Cookie}", LoggingTestKit.State(LoggingTestKit.WithId(logs, 3000)[1], "Headers"), StringComparison.Ordinal);
        Assert.Contains($"{SetCookieHeader}: {SetCookie}", LoggingTestKit.State(LoggingTestKit.WithId(logs, 3001)[0], "Headers"), StringComparison.Ordinal);
        int checkedRecords = LoggingTestKit.AssertRecords(logs, static record => record.Level is >= LogLevel.Debug, static text => Assert.DoesNotContain(Session, text ?? string.Empty, StringComparison.Ordinal));
        Assert.True(checkedRecords is > 0);
    }

    [Theory]
    [MemberData(nameof(EchoingAnswers))]
    public async Task NoExceptionCarriesASessionThatTheServerEchoesAsync(HttpStatusCode status, string contentType, string body)
    {
        using FakeHttpHandler stubServer = FakeHttpHandler.Answering(status, contentType, body);
        await using ServiceProvider provider = CreateProvider(stubServer, LogLevel.Debug);

        AzuraCastException exception = await Assert.ThrowsAnyAsync<AzuraCastException>(async () => await CreateClient(provider).Account.RegisterPasskeyAsync(Session, CreateRequest(), TestContext.Current.CancellationToken));

        Assert.DoesNotContain(Session, exception.ToString(), StringComparison.Ordinal);
        string excerpt = (exception as AzuraCastApiException)?.ResponseExcerpt ?? (exception as AzuraCastResponseFormatException)?.ResponseExcerpt ?? string.Empty;
        Assert.DoesNotContain(Session, excerpt, StringComparison.Ordinal);
        LoggingTestKit.AssertRecords(provider.GetFakeLogCollector(), static _ => true, static text => Assert.DoesNotContain(Session, text ?? string.Empty, StringComparison.Ordinal));
    }

    [Fact]
    public async Task TwoConnectionsOfTheSharedClientNeverExchangeTheirSessionsAsync()
    {
        using HttpLocalServer server = new(AnswerWithTheSessionOfTheKey);
        ServiceCollection services = RootTestKit.CreateServices();
        services.AddAzuraCastClientFactory();
        await using ServiceProvider provider = services.BuildServiceProvider();
        IAzuraCastClientFactory factory = provider.GetRequiredService<IAzuraCastClientFactory>();
        IAzuraCastClient first = factory.Create(new AzuraCastConnection(server.CreateAddress("127.0.0.1"), "FAKE-KEY-FIRST", allowInsecureHttp: true));
        IAzuraCastClient second = factory.Create(new AzuraCastConnection(server.CreateAddress("127.0.0.1"), "FAKE-KEY-SECOND", allowInsecureHttp: true));

        AzuraCastPasskeyRegistration ofFirst = await first.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);
        AzuraCastPasskeyRegistration ofSecond = await second.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);
        await first.Account.RegisterPasskeyAsync(ofFirst.Session, CreateRequest(), TestContext.Current.CancellationToken);
        await second.Account.RegisterPasskeyAsync(ofSecond.Session, CreateRequest(), TestContext.Current.CancellationToken);
        await first.Account.GetPasskeyRegistrationAsync(TestContext.Current.CancellationToken);

        IReadOnlyList<HttpSeenRequest> seen = server.Seen;
        Assert.Equal(5, seen.Count);
        Assert.Null(seen[0].Header(CookieHeader));
        Assert.Null(seen[1].Header(CookieHeader));
        Assert.Equal("app_session=FAKE-KEY-FIRST-SESSION", seen[2].Header(CookieHeader));
        Assert.Equal("app_session=FAKE-KEY-SECOND-SESSION", seen[3].Header(CookieHeader));
        Assert.Null(seen[4].Header(CookieHeader));
    }

    private static HttpLocalResponse AnswerWithTheSessionOfTheKey(HttpSeenRequest request)
    {
        if (request.Method != HttpMethod.Get)
            return HttpLocalResponse.Json(RecordedKit.StatusBody);

        Dictionary<string, string> headers = [with(StringComparer.Ordinal)];
        headers[SetCookieHeader] = $"app_session={request.Header(RecordedAzuraCastClient.KeyHeader)}-SESSION; Path=/; HttpOnly";
        HttpLocalResponse answer = HttpLocalResponse.Json(ReadOptionsBody());
        return new HttpLocalResponse() { Body = answer.Body, Headers = headers };
    }

    private static HttpResponseMessage Answer(HttpSeenRequest request)
        => (request.Method == HttpMethod.Get)
            ? CreateRegistrationAnswer([SetCookie])
            : FakeHttpHandler.Json(RecordedKit.StatusBody);

    private static HttpResponseMessage CreateEchoingAnswer()
    {
        HttpResponseMessage response = FakeHttpHandler.Json(RecordedKit.StatusBody);
        response.Headers.Add(EchoHeader, Cookie);
        return response;
    }

    private static HttpResponseMessage CreateRegistrationAnswer(IReadOnlyList<string> cookies)
    {
        HttpResponseMessage response = FakeHttpHandler.Json(ReadOptionsBody());
        foreach (string cookie in cookies)
        {
            response.Headers.TryAddWithoutValidation(SetCookieHeader, cookie);
        }

        return response;
    }

    /// <summary>
    /// Gives the recorded answer of the server with the header of a cookie, which the recorder does not keep.
    /// </summary>
    private static RecordedFixture CreateRecordedRegistration(string cookie)
    {
        RecordedFixture recorded = FixtureFiles.Read("account-webauthn-register");
        Dictionary<string, string> headers = [with(StringComparer.Ordinal)];
        if (!string.IsNullOrEmpty(cookie))
            headers[SetCookieHeader] = cookie;

        return new RecordedFixture()
        {
            Method = recorded.Method,
            Path = recorded.Path,
            Status = recorded.Status,
            ContentType = recorded.ContentType,
            Headers = headers,
            Body = recorded.Body
        };
    }

    private static string ReadOptionsBody()
        => FixtureFiles.Read("account-webauthn-register").Body ?? throw new InvalidOperationException("The fixture has no body.");

    private static AzuraCastAccountWebAuthnRegistrationUpdateRequest CreateRequest()
    {
        AzuraCastAccountWebAuthnAttestationRequest attestation = new() { ClientDataJSON = "Y2xpZW50", AttestationObject = "YXR0ZXN0" };
        return new AzuraCastAccountWebAuthnRegistrationUpdateRequest() { Name = "Test passkey", CreateResponse = attestation };
    }

    private static ServiceProvider CreateProvider(HttpMessageHandler server, LogLevel minimumLevel = LogLevel.Information)
    {
        ServiceCollection services = RootTestKit.CreateServices(minimumLevel);
        services.AddAzuraCastClientFactory(RootTestKit.Server(server));
        return services.BuildServiceProvider();
    }

    private static IAzuraCastClient CreateClient(IServiceProvider provider)
        => provider.GetRequiredService<IAzuraCastClientFactory>().Create(HttpTestHost.CreateConnection());
}
