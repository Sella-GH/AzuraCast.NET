using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.Users;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.Users;

/// <summary>
/// The users area of the administration sends the right request for each operation and reads the recorded answer.
/// </summary>
public sealed class AdminUsersApiTests
{
    public static TheoryData<Func<IAzuraCastClient, Task>> NullRequestCalls
        => new()
        {
            static async client => await client.Admin.Users.CreateAsync(NullArgument.Of<AzuraCastUserCreateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Admin.Users.UpdateAsync(4, NullArgument.Of<AzuraCastUserUpdateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Admin.Users.CreateLoginTokenAsync(NullArgument.Of<AzuraCastLoginTokenCreateRequest>(), TestContext.Current.CancellationToken)
        };

    [Fact]
    public async Task AUserIsReadWithItsRoleAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-users-4");

        AzuraCastAdminUserWithDetails user = await recorded.Client.Admin.Users.GetAsync(4, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/user/4");
        Assert.Equal(4, user.Id);
        Assert.Equal("rw88-user@example.com", user.Email);
        Assert.Equal("en_US", user.Locale);
        Assert.Equal(5, Assert.Single(user.Roles).Id);
    }

    [Fact]
    public async Task AUserIsCreatedAndReturnedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-users-create");
        AzuraCastUserCreateRequest body = new()
        {
            Email = "rw88-user@example.com",
            AuthPassword = "rw88-not-a-real-password",
            Name = "rw88-user",
            Locale = "en_US",
            Show24HourTime = true,
            Roles = [5]
        };

        AzuraCastAdminUserWithDetails user = await recorded.Client.Admin.Users.CreateAsync(body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/users", """{"email":"rw88-user@example.com","auth_password":"rw88-not-a-real-password","name":"rw88-user","locale":"en_US","show_24_hour_time":true,"roles":[5]}""");
        Assert.Equal(4, user.Id);
        Assert.Equal("rw88-user", user.Name);
        Assert.True(user.Show24HourTime);
    }

    [Fact]
    public async Task AUserIsUpdatedWithTheIdAndTheChangedPropertiesAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-users-4-update");
        AzuraCastUserUpdateRequest body = new() { Name = "rw88-user-renamed", Roles = [5] };

        await recorded.Client.Admin.Users.UpdateAsync(4, body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/user/4", """{"name":"rw88-user-renamed","roles":[5]}""");
    }

    [Fact]
    public async Task AUserIsDeletedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-users-4-delete");

        await recorded.Client.Admin.Users.DeleteAsync(4, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/user/4");
    }

    [Fact]
    public async Task TheLoginTokensAreListedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-login-tokens");

        IReadOnlyList<AzuraCastUserLoginTokenWithLinks> tokens = await recorded.Client.Admin.Users.ListLoginTokensAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/login_tokens");
        AzuraCastUserLoginTokenWithLinks token = Assert.Single(tokens);
        Assert.Equal("2ce9c3d162134ecb", token.Id);
        Assert.Equal(AzuraCastLoginTokenType.ResetPassword, token.Type);
    }

    [Fact]
    public async Task ALoginTokenIsReadByItsIdAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-login-tokens-one");

        AzuraCastUserLoginTokenWithLinks token = await recorded.Client.Admin.Users.GetLoginTokenAsync("4c6d6cd09f516803", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/login_token/4c6d6cd09f516803");
        Assert.Equal("4c6d6cd09f516803", token.Id);
        Assert.Equal(AzuraCastLoginTokenType.Login, token.Type);
        Assert.Equal("rw88 token", token.Comment);
        Assert.Equal(4, token.User.Id);
    }

    [Fact]
    public async Task ALoginTokenIsCreatedAndReturnedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-login-tokens-create");
        AzuraCastLoginTokenCreateRequest body = new() { User = "4", Type = AzuraCastLoginTokenType.Login, Comment = "rw88 token", ExpiresMinutes = 10 };

        AzuraCastAdminNewLoginTokenResponse response = await recorded.Client.Admin.Users.CreateLoginTokenAsync(body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/login_tokens", """{"user":"4","type":"login","comment":"rw88 token","expires_minutes":10}""");
        Assert.True(response.Success);
        Assert.Equal("4c6d6cd09f516803", response.Record.Id);
        Assert.Equal(4, response.Record.User.Id);
    }

    [Fact]
    public async Task ALoginTokenIsDeletedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-login-tokens-delete");

        await recorded.Client.Admin.Users.DeleteLoginTokenAsync("4c6d6cd09f516803", TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/login_token/4c6d6cd09f516803");
    }

    [Theory]
    [MemberData(nameof(NullRequestCalls))]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await call(recorded.Client));
    }

    [Fact]
    public async Task APathValueThatCannotBeASegmentIsRejectedBeforeAnyRequestAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsPathValueAsync(recorded, "loginTokenId", async value => await recorded.Client.Admin.Users.DeleteLoginTokenAsync(value, TestContext.Current.CancellationToken));
    }
}
