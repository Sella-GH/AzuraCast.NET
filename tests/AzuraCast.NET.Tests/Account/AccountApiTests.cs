using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Account;

/// <summary>
/// The operations of <see cref="IAzuraCastAccountApi"/>, which all send the key.
/// </summary>
public sealed class AccountApiTests
{
    private const string Account = "/api/frontend/account";
    private const string Dashboard = "/api/frontend/dashboard";

    public static TheoryData<string, Func<IAzuraCastClient, string, Task>> PathCalls
        => new()
        {
            { "apiKeyId", static async (client, value) => await client.Account.GetApiKeyAsync(value, TestContext.Current.CancellationToken) },
            { "apiKeyId", static async (client, value) => await client.Account.DeleteApiKeyAsync(value, TestContext.Current.CancellationToken) },
            { "passkeyId", static async (client, value) => await client.Account.GetPasskeyAsync(value, TestContext.Current.CancellationToken) },
            { "passkeyId", static async (client, value) => await client.Account.DeletePasskeyAsync(value, TestContext.Current.CancellationToken) }
        };

    public static TheoryData<Func<IAzuraCastClient, Task>> NullRequestCalls
        => new()
        {
            static async client => await client.Account.UpdateMeAsync(NullArgument.Of<AzuraCastAccountMeUpdateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Account.ChangePasswordAsync(NullArgument.Of<AzuraCastChangePasswordRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Account.RegisterTwoFactorAsync(NullArgument.Of<AzuraCastAccountTwoFactorUpdateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Account.CreateApiKeyAsync(NullArgument.Of<AzuraCastAccountApiKeyCreateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Account.RegisterPasskeyAsync("FAKE0SESSION", NullArgument.Of<AzuraCastAccountWebAuthnRegistrationUpdateRequest>(), TestContext.Current.CancellationToken)
        };

    public static TheoryData<string, string, Func<IAzuraCastClient, Task>> MissingRecordCalls
        => new()
        {
            { "account-api-key-not-found", $"{Account}/api-key/missing", static async client => await client.Account.GetApiKeyAsync("missing", TestContext.Current.CancellationToken) },
            { "account-api-key-missing-delete-not-found", $"{Account}/api-key/missing", static async client => await client.Account.DeleteApiKeyAsync("missing", TestContext.Current.CancellationToken) },
            { "account-passkey-not-found", $"{Account}/passkey/missing", static async client => await client.Account.GetPasskeyAsync("missing", TestContext.Current.CancellationToken) },
            { "account-passkey-missing-delete-not-found", $"{Account}/passkey/missing", static async client => await client.Account.DeletePasskeyAsync("missing", TestContext.Current.CancellationToken) }
        };

    [Fact]
    public async Task GetMeReadsTheAccountAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-me");

        AzuraCastAccountMe me = await recorded.Client.Account.GetMeAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Account}/me"));
        Assert.Equal(2, me.Id);
        Assert.Equal("Super Administrator", Assert.Single(me.Roles).Name);
    }

    [Fact]
    public async Task UpdateMeSendsOnlyTheValuesThatAreSetAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-me-update");
        AzuraCastAccountMeUpdateRequest request = new() { Email = "admin@example.com", Name = "System Administrator" };

        await recorded.Client.Account.UpdateMeAsync(request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, $"{Account}/me");
        CallAssert.AssertSentKey(sent);
        Assert.Equal("""{"email":"admin@example.com","name":"System Administrator"}""", sent.Body);
    }

    [Fact]
    public async Task ChangePasswordSendsBothPasswordsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-password-update");
        AzuraCastChangePasswordRequest request = new() { CurrentPassword = "current-secret", NewPassword = "new-secret" };

        await recorded.Client.Account.ChangePasswordAsync(request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, $"{Account}/password");
        CallAssert.AssertSentKey(sent);
        Assert.Equal("""{"current_password":"current-secret","new_password":"new-secret"}""", sent.Body);
    }

    [Fact]
    public async Task ChangePasswordWithAWrongCurrentPasswordThrowsValidationAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-password-wrong");
        AzuraCastChangePasswordRequest request = new() { CurrentPassword = "wrong", NewPassword = "new-secret" };

        AzuraCastValidationException exception = await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await recorded.Client.Account.ChangePasswordAsync(request, TestContext.Current.CancellationToken));

        Assert.Contains("Invalid current password", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GetTwoFactorReadsTheStatusAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-two-factor");

        AzuraCastAccountTwoFactorStatus status = await recorded.Client.Account.GetTwoFactorAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Account}/two-factor"));
        Assert.False(status.TwoFactorEnabled);
    }

    [Fact]
    public async Task RegisterTwoFactorWithoutACodeReturnsTheSecretToScanAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-two-factor-register");

        AzuraCastAccountTwoFactorRegistrationResult result = await recorded.Client.Account.RegisterTwoFactorAsync(new AzuraCastAccountTwoFactorUpdateRequest(), TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, $"{Account}/two-factor");
        CallAssert.AssertSentKey(sent);
        Assert.Equal("{}", sent.Body);
        Assert.Equal("<secret>", result.Secret);
        Assert.StartsWith("otpauth://", result.TotpUri, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RegisterTwoFactorWithACodeSendsSecretAndCodeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedKit.Status("PUT", $"{Account}/two-factor"));
        AzuraCastAccountTwoFactorUpdateRequest request = new() { Secret = "FAKE-SECRET-0001", Otp = "123456" };

        AzuraCastAccountTwoFactorRegistrationResult result = await recorded.Client.Account.RegisterTwoFactorAsync(request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Put, $"{Account}/two-factor");
        CallAssert.AssertSentKey(sent);
        Assert.Equal("""{"secret":"FAKE-SECRET-0001","otp":"123456"}""", sent.Body);
        Assert.True(result.Success);
    }

    [Fact]
    public async Task DeleteTwoFactorSendsADeleteAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-two-factor-delete");

        await recorded.Client.Account.DeleteTwoFactorAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Delete, $"{Account}/two-factor"));
    }

    [Fact]
    public async Task ListApiKeysReadsTheKeysAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-api-keys");

        IReadOnlyList<AzuraCastApiKey> keys = await recorded.Client.Account.ListApiKeysAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Account}/api-keys"));
        Assert.Equal(2, keys.Count);
        Assert.Single(keys, static key => string.Equals(key.Comment, "Probe account key", StringComparison.Ordinal));
    }

    [Fact]
    public async Task GetApiKeyReadsOneKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-api-key-probe");

        AzuraCastApiKey key = await recorded.Client.Account.GetApiKeyAsync("e010078f28a7bb42", TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Account}/api-key/e010078f28a7bb42"));
        Assert.Equal("e010078f28a7bb42", key.Id);
    }

    [Fact]
    public async Task CreateApiKeySendsTheCommentAndReturnsTheNewKeyAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-api-key-create");
        AzuraCastAccountApiKeyCreateRequest request = new() { Comment = "Test key" };

        AzuraCastAccountNewApiKey created = await recorded.Client.Account.CreateApiKeyAsync(request, TestContext.Current.CancellationToken);

        RecordedRequest sent = CallAssert.Sent(recorded, HttpMethod.Post, $"{Account}/api-keys");
        CallAssert.AssertSentKey(sent);
        Assert.Equal("""{"comment":"Test key"}""", sent.Body);
        Assert.Equal("<api key>", created.Key);
        Assert.Equal("a6eb59be7bca79a6", created.Id);
    }

    [Fact]
    public async Task DeleteApiKeySendsADeleteWithTheIdInThePathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-api-key-delete");

        await recorded.Client.Account.DeleteApiKeyAsync("a6eb59be7bca79a6", TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Delete, $"{Account}/api-key/a6eb59be7bca79a6"));
    }

    [Fact]
    public async Task ListPasskeysReadsTheListAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("account-passkeys");

        IReadOnlyList<AzuraCastAccountPasskey> passkeys = await recorded.Client.Account.ListPasskeysAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Account}/passkeys"));
        Assert.Empty(passkeys);
    }

    [Fact]
    public async Task GetPasskeyReadsOnePasskeyAsync()
    {
        RecordedFixture answer = RecordedFixture.Create("GET", $"{Account}/passkey/AbCd-1234", 200, MediaTypeNames.Application.Json, """{"id":"AbCd-1234","created_at":1797016000,"name":"Test passkey","links":{}}""");
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], answer);

        AzuraCastAccountPasskey passkey = await recorded.Client.Account.GetPasskeyAsync("AbCd-1234", TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Account}/passkey/AbCd-1234"));
        Assert.Equal("Test passkey", passkey.Name);
    }

    [Fact]
    public async Task DeletePasskeySendsADeleteWithTheIdInThePathAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Create([], RecordedKit.Status("DELETE", $"{Account}/passkey/AbCd-1234"));

        await recorded.Client.Account.DeletePasskeyAsync("AbCd-1234", TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Delete, $"{Account}/passkey/AbCd-1234"));
    }

    [Fact]
    public async Task GetDashboardChartsSendsAGetAndReadsTheChartsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("dashboard-charts");

        AzuraCastDashboardCharts charts = await recorded.Client.Account.GetDashboardChartsAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Dashboard}/charts"));
        Assert.NotEmpty(charts.Average.Metrics);
    }

    [Fact]
    public async Task ListDashboardStationsReadsTheStationsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("dashboard-stations");

        IReadOnlyList<AzuraCastNowPlayingWithLinks> stations = await recorded.Client.Account.ListDashboardStationsAsync(cancellationToken: TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Dashboard}/stations"));
        Assert.NotEmpty(stations);
    }

    [Fact]
    public async Task ListNotificationsReadsTheNotificationsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("dashboard-notifications");

        IReadOnlyList<AzuraCastNotification> notifications = await recorded.Client.Account.ListNotificationsAsync(TestContext.Current.CancellationToken);

        CallAssert.AssertSentKey(CallAssert.Sent(recorded, HttpMethod.Get, $"{Dashboard}/notifications"));
        Assert.Equal("notification-donation", Assert.Single(notifications).Id);
    }

    [Theory]
    [MemberData(nameof(MissingRecordCalls))]
    public async Task AKeyOrPasskeyThatDoesNotExistThrowsNotFoundAsync(string recorded, string path, Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient client = RecordedAzuraCastClient.FromFixtures(recorded);

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await call(client.Client));

        Assert.Equal(path, exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(PathCalls))]
    public async Task APathValueThatCannotBeASegmentIsRejectedBeforeAnyRequestAsync(string paramName, Func<IAzuraCastClient, string, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsPathValueAsync(recorded, paramName, async value => await call(recorded.Client, value));
    }

    [Theory]
    [MemberData(nameof(NullRequestCalls))]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await call(recorded.Client));
    }
}
