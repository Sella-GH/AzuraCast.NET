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
}
