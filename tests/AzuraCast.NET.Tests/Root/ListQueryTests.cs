using System;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Admin.Users;
using AzuraCast.Api.Operations;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The search, the sorting and the filters of every list that has them, sent by the method for the whole list and by the one for a page.
/// </summary>
public sealed class ListQueryTests
{
    private const string SentPage = "per_page=50&page=2&";

    [Fact]
    public void EveryPagedListWithAQueryIsCalledWithAllItsParameters()
    {
        string[] described = [.. RequestDescriptionList.Collect().Where(static description => description.Parameters.Any(static parameter => string.Equals(parameter.Name, AzuraCastParameterNames.PerPage, StringComparison.Ordinal))).Select(NamesOf).Where(static names => names.Length is > 0).Order(StringComparer.Ordinal)];
        string[] called = [.. ListQueryCases.Lists.Select(static row => NamesOf(row.Data.Item1)).Order(StringComparer.Ordinal)];

        Assert.Equal(22, called.Length);
        Assert.Equal(described, called);
    }

    [Theory]
    [MemberData(nameof(ListQueryCases.Lists), MemberType = typeof(ListQueryCases))]
    public async Task TheWholeListSendsItsQueryAsync(string path, Func<IAzuraCastClient, Task> whole, Func<IAzuraCastClient, AzuraCastPageRequest, Task> page)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(whole);
        ArgumentNullException.ThrowIfNull(page);

        string sent = path.Replace(ListQueryCases.PageMark, string.Empty, StringComparison.Ordinal);
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", sent, MediaTypeNames.Application.Json, "[]");

        await whole(recorded.Client);

        CallAssert.Sent(recorded, HttpMethod.Get, sent);
    }

    [Theory]
    [MemberData(nameof(ListQueryCases.Lists), MemberType = typeof(ListQueryCases))]
    public async Task APageSendsTheQueryOfTheWholeListAsync(string path, Func<IAzuraCastClient, Task> whole, Func<IAzuraCastClient, AzuraCastPageRequest, Task> page)
    {
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(whole);
        ArgumentNullException.ThrowIfNull(page);

        string sent = path.Replace(ListQueryCases.PageMark, SentPage, StringComparison.Ordinal);
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", sent, MediaTypeNames.Application.Json, """{"page":2,"per_page":50,"total":0,"total_pages":1,"links":{"first":"/1","previous":"/1","next":"/1","last":"/1"},"rows":[]}""");
        AzuraCastPageRequest request = new() { Number = 2, Size = 50 };

        await page(recorded.Client, request);

        CallAssert.Sent(recorded, HttpMethod.Get, sent);
    }

    [Fact]
    public async Task AnEmptyQuerySendsNoParameterAsync()
    {
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", "/api/admin/users", MediaTypeNames.Application.Json, "[]");
        AzuraCastAdminUsersListQuery query = new();

        await recorded.Client.Admin.Users.ListAsync(query, TestContext.Current.CancellationToken);

        CallAssert.Sent(recorded, HttpMethod.Get, "/api/admin/users");
    }

    [Theory]
    [MemberData(nameof(ListQueryCases.EndsWithoutAStart), MemberType = typeof(ListQueryCases))]
    public async Task AnEndWithoutAStartIsRefusedBeforeARequestIsSentAsync(string list, Func<IAzuraCastClient, Task> call)
    {
        ArgumentException.ThrowIfNullOrEmpty(list);
        ArgumentNullException.ThrowIfNull(call);

        using RecordedAzuraCastClient recorded = RecordedKit.Create([]);

        ArgumentException exception = await Assert.ThrowsAsync<ArgumentException>(async () => await call(recorded.Client));

        Assert.Equal("query", exception.ParamName);
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }

    private static string NamesOf(AzuraCastRequestDescription description)
        => string.Join(' ', description.Parameters.Where(static parameter => parameter.Location is AzuraCastParameterLocation.Query).Select(static parameter => parameter.Name).Where(static name => name is not (AzuraCastParameterNames.PerPage or AzuraCastParameterNames.Page)));

    private static string NamesOf(string path)
    {
        string query = path[(path.IndexOf('?', StringComparison.Ordinal) + 1)..].Replace(ListQueryCases.PageMark, string.Empty, StringComparison.Ordinal);
        return string.Join(' ', query.Split('&').Select(static pair => Uri.UnescapeDataString(pair.Split('=')[0])));
    }
}
