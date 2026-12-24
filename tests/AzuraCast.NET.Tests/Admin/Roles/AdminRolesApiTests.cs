using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.Roles;
using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Admin.Roles;

/// <summary>
/// The roles area of the administration sends the right request for each operation and reads the recorded answer.
/// </summary>
public sealed class AdminRolesApiTests
{
    public static TheoryData<Func<IAzuraCastClient, Task>> NullRequestCalls
        => new()
        {
            static async client => await client.Admin.Roles.CreateAsync(NullArgument.Of<AzuraCastAdminRoleCreateRequest>(), TestContext.Current.CancellationToken),
            static async client => await client.Admin.Roles.UpdateAsync(5, NullArgument.Of<AzuraCastAdminRoleUpdateRequest>(), TestContext.Current.CancellationToken)
        };

    [Fact]
    public async Task TheRolesAreListedWithTheirStationPermissionsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-roles");

        IReadOnlyList<AzuraCastAdminRole> roles = await recorded.Client.Admin.Roles.ListAsync(cancellationToken: TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/roles");
        Assert.Equal(3, roles.Count);
        AzuraCastAdminRoleStationPermission station = Assert.Single(roles[0].Permissions.Station);
        Assert.Equal(1, station.Id);
        Assert.Contains(AzuraCastStationPermission.Media, station.Permissions);
        Assert.Equal(AzuraCastGlobalPermission.All, Assert.Single(roles[2].Permissions.Global));
        Assert.True(roles[2].IsSuperAdmin);
    }

    [Fact]
    public async Task ARoleIsReadWithTheStationPermissionsThatWereSetAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-roles-5");

        AzuraCastAdminRole role = await recorded.Client.Admin.Roles.GetAsync(5, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/role/5");
        Assert.Equal(5, role.Id);
        Assert.Equal("rw88-role-renamed", role.Name);
        Assert.Equal(AzuraCastGlobalPermission.View, Assert.Single(role.Permissions.Global));
        AzuraCastAdminRoleStationPermission station = Assert.Single(role.Permissions.Station);
        Assert.Equal(1, station.Id);
        Assert.Equal([AzuraCastStationPermission.View, AzuraCastStationPermission.Reports], station.Permissions);
    }

    [Fact]
    public async Task ARoleIsCreatedAndReturnedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-roles-create");
        AzuraCastAdminRoleStationPermissionRequest stationPermission = new() { Id = 1, Permissions = [AzuraCastStationPermission.Reports, AzuraCastStationPermission.View] };
        AzuraCastAdminRolePermissionsRequest permissions = new() { Global = [AzuraCastGlobalPermission.View], Station = [stationPermission] };
        AzuraCastAdminRoleCreateRequest body = new() { Name = "rw88-role", Permissions = permissions };

        AzuraCastAdminRole role = await recorded.Client.Admin.Roles.CreateAsync(body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Post, "/api/admin/roles", """{"name":"rw88-role","permissions":{"global":["view administration"],"station":[{"id":1,"permissions":["view station reports","view station management"]}]}}""");
        Assert.Equal(5, role.Id);
        Assert.Equal("rw88-role", role.Name);
    }

    [Fact]
    public async Task ARoleIsUpdatedWithTheIdAndThePermissionsInTheDocumentShapeAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-roles-5-update");
        AzuraCastAdminRoleStationPermissionRequest stationPermission = new() { Id = 1, Permissions = [AzuraCastStationPermission.Reports, AzuraCastStationPermission.View] };
        AzuraCastAdminRolePermissionsRequest permissions = new() { Global = [AzuraCastGlobalPermission.View], Station = [stationPermission] };
        AzuraCastAdminRoleUpdateRequest body = new() { Name = "rw88-role-renamed", Permissions = permissions };

        await recorded.Client.Admin.Roles.UpdateAsync(5, body, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Put, "/api/admin/role/5", """{"name":"rw88-role-renamed","permissions":{"global":["view administration"],"station":[{"id":1,"permissions":["view station reports","view station management"]}]}}""");
    }

    [Fact]
    public async Task ARoleIsDeletedAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-roles-5-delete");

        await recorded.Client.Admin.Roles.DeleteAsync(5, TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Delete, "/api/admin/role/5");
    }

    [Fact]
    public async Task ThePermissionCatalogueListsTheGlobalAndTheStationPermissionsAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-permissions");

        AzuraCastAdminPermissions permissions = await recorded.Client.Admin.Roles.GetPermissionsAsync(TestContext.Current.CancellationToken);

        AdminResourceTestSupport.AssertRequest(recorded, HttpMethod.Get, "/api/admin/permissions");
        Assert.Equal("administer all", permissions.Global[0].Id);
        Assert.Equal("All Permissions", permissions.Global[0].Name);
        Assert.Contains(permissions.Station, static permission => string.Equals(permission.Id, "view station management", StringComparison.Ordinal));
    }

    [Fact]
    public async Task AMissingRecordIsANotFoundExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-role-not-found");

        AzuraCastNotFoundException exception = await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await recorded.Client.Admin.Roles.GetAsync(99999, TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/role/99999", exception.RequestPath);
    }

    [Fact]
    public async Task AKeyWithoutThePermissionIsAPermissionDeniedExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-roles-denied");

        AzuraCastPermissionDeniedException exception = await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await recorded.Client.Admin.Roles.ListAsync(cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/roles", exception.RequestPath);
    }

    [Fact]
    public async Task ARejectedRequestIsAValidationExceptionAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures("admin-roles-validation");

        AzuraCastAdminRoleCreateRequest body = new() { Name = string.Empty };

        AzuraCastValidationException exception = await Assert.ThrowsAsync<AzuraCastValidationException>(async () => await recorded.Client.Admin.Roles.CreateAsync(body, TestContext.Current.CancellationToken));

        Assert.Equal("/api/admin/roles", exception.RequestPath);
    }

    [Theory]
    [MemberData(nameof(NullRequestCalls))]
    public async Task ANullRequestIsRejectedBeforeAnyRequestAsync(Func<IAzuraCastClient, Task> call)
    {
        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures();

        await CallAssert.RejectsNullAsync(recorded, "request", async () => await call(recorded.Client));
    }
}
