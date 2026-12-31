using System;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.Api.Http;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.DependencyInjection;

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The cookie of one request next to the handlers of a consumer: it goes only to the origin of its connection and leaves the cookies of others alone.
/// </summary>
public sealed class HttpCookieHandlerTests
{
    private const string Cookie = "app_session=FAKE0SESSION";

    [Fact]
    public async Task ARequestThatAHandlerSendsElsewhereGoesWithoutTheCookieAsync()
    {
        using FakeHttpHandler mockServer = FakeHttpHandler.Answering(static _ => FakeHttpHandler.Json(RecordedKit.StatusBody));
        using FakeHttpTargetChangingHandler stubElsewhere = new(new Uri("https://other.example/api/frontend/account/webauthn/register"));
        using HttpTestHost host = new(mockServer, configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => stubElsewhere));

        await SendWithCookieAsync(host, HttpTestHost.CreateConnection());

        HttpSeenRequest seen = Assert.Single(mockServer.Seen);
        Assert.Equal("other.example", seen.Uri.Host);
        Assert.Null(seen.Header("Cookie"));
    }

    [Fact]
    public async Task TheCookieOfAConsumerStaysNextToTheOneOfTheRequestAsync()
    {
        using HttpLocalServer server = new(static _ => HttpLocalResponse.Json(RecordedKit.StatusBody));
        using FakeHttpCookieAddingHandler mockConsumer = new("proxy=1");
        using HttpTestHost host = new(configureBuilders: builders => builders.Client.AddHttpMessageHandler(() => mockConsumer));
        AzuraCastConnection connection = new(server.CreateAddress("127.0.0.1"), HttpTestHost.Key, allowInsecureHttp: true);

        await SendWithCookieAsync(host, connection);

        Assert.Equal($"proxy=1; {Cookie}", Assert.Single(server.Seen).Header("Cookie"));
        Assert.Equal(["proxy=1"], mockConsumer.CookiesAfterwards);
    }

    private static async Task SendWithCookieAsync(HttpTestHost host, AzuraCastConnection connection)
    {
        AzuraCastRequestBuilder<AzuraCastAccountWebAuthnRegistrationUpdateRequest, AzuraCastStatus> request = new(AccountOperations.PutAccountWebAuthnRegister);
        AzuraCastAccountWebAuthnAttestationRequest attestation = new() { ClientDataJSON = "Y2xpZW50", AttestationObject = "YXR0ZXN0" };
        AzuraCastAccountWebAuthnRegistrationUpdateRequest body = new() { Name = "Test passkey", CreateResponse = attestation };
        request.WithBody(body).WithCookie("app_session", "FAKE0SESSION");

        await host.Sender.SendStatusAsync(connection, request, TestContext.Current.CancellationToken);
    }
}
