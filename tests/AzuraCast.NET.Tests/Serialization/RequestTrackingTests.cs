using System.Text.Json;

using AzuraCast.Api.Admin.Roles;
using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Playlists;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class RequestTrackingTests
{
    [Fact]
    public void AnInterfaceReportsAPropertyThatItDoesNotKnowAsSet()
    {
        IAzuraCastRequestBody request = new AzuraCastStationPlaylistCreateRequest();

        Assert.False(request.IsPropertySet("name"));
        Assert.True(request.IsPropertySet("not_a_property"));
    }

    [Fact]
    public void APropertyThatWasSetToNullIsWrittenAsNull()
    {
        AzuraCastStationPlaylistCreateRequest request = new() { Name = "Morning", Description = null };

        Assert.Equal("""{"name":"Morning","description":null}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest));
    }

    [Fact]
    public void AnEmptyListOfANestedRequestIsWritten()
    {
        AzuraCastAdminRoleCreateRequest request = new() { Name = "Editors", Permissions = new() { Global = [AzuraCastGlobalPermission.View], Station = [] } };

        Assert.Equal
        (
            """{"name":"Editors","permissions":{"global":["view administration"],"station":[]}}""",
            JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastAdminRoleCreateRequest)
        );
    }
}
