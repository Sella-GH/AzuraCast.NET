using System.Text.Json;

using AzuraCast.Api.Admin.Roles;
using AzuraCast.Api.Serialization;
using AzuraCast.Api.Stations.Playlists;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class RequestTrackingTests
{
    [Fact]
    public void ARequestWithoutAnyPropertyIsAnEmptyObject()
    {
        AzuraCastStationPlaylistCreateRequest request = new();

        Assert.Equal("{}", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest));
    }

    [Fact]
    public void APropertyThatWasSetToNullIsWrittenAsNull()
    {
        AzuraCastStationPlaylistCreateRequest request = new() { Name = "Morning", Description = null };

        Assert.Equal("""{"name":"Morning","description":null}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest));
    }

    [Fact]
    public void ARequiredPropertyIsAlwaysWritten()
    {
        AzuraCastAdminRoleCreateRequest request = new() { Name = "Editors" };

        Assert.Equal("""{"name":"Editors"}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastAdminRoleCreateRequest));
    }

    [Fact]
    public void ANestedRequestTracksItsOwnProperties()
    {
        AzuraCastAdminRoleCreateRequest request = new() { Name = "Editors", Permissions = new() { Global = [AzuraCastGlobalPermission.View], Station = [] } };

        Assert.Equal
        (
            """{"name":"Editors","permissions":{"global":["view administration"],"station":[]}}""",
            JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastAdminRoleCreateRequest)
        );
    }

    [Fact]
    public void AnEnumIsWrittenWithTheNameOfTheWire()
    {
        AzuraCastStationPlaylistCreateRequest request = new() { Type = AzuraCastPlaylistType.OncePerXSongs, PlayPerSongs = 3, IsEnabled = false };

        Assert.Equal
        (
            """{"type":"once_per_x_songs","is_enabled":false,"play_per_songs":3}""",
            JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest)
        );
    }

    [Fact]
    public void AWithExpressionKeepsWhatWasSetAndMarksWhatItSets()
    {
        AzuraCastStationPlaylistCreateRequest original = new() { Name = "Morning", Description = null };

        AzuraCastStationPlaylistCreateRequest copy = original with { Weight = 5 };

        Assert.Equal("""{"name":"Morning","description":null,"weight":5}""", JsonSerializer.Serialize(copy, AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest));
        Assert.Equal("""{"name":"Morning","description":null}""", JsonSerializer.Serialize(original, AzuraCastJsonContext.AzuraCastStationPlaylistCreateRequest));
    }

    [Fact]
    public void AnInterfaceReportsAPropertyThatItDoesNotKnowAsSet()
    {
        IAzuraCastRequestBody request = new AzuraCastStationPlaylistCreateRequest();

        Assert.False(request.IsPropertySet("name"));
        Assert.True(request.IsPropertySet("not_a_property"));
    }
}
