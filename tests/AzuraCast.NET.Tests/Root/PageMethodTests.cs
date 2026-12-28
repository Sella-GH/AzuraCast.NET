using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Mime;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests.Root;

/// <summary>
/// The page method of every paged list, answered by a page that holds the rows of the recorded whole list.
/// </summary>
public sealed class PageMethodTests
{
    [Fact]
    public void EveryPageDescriptionHasACall()
    {
        int pages = RequestDescriptionList.Collect()
            .Select(static description => description.GetType().GenericTypeArguments[1])
            .Count(static type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(AzuraCastPage<>));

        Assert.Equal(pages, PageMethodCases.PageCalls.Count);
    }

    [Theory]
    [MemberData(nameof(PageMethodCases.PageCalls), MemberType = typeof(PageMethodCases))]
    public async Task APageMethodSendsTheQueryOfItsListWithThePageAndReadsTheRowsAsync(string wholeList, Func<IAzuraCastClient, AzuraCastPageRequest, Task<int>> call)
    {
        ArgumentNullException.ThrowIfNull(call);

        RecordedFixture whole = FixtureFiles.Read(wholeList);
        using JsonDocument rows = JsonDocument.Parse(whole.Body!);
        int count = rows.RootElement.GetArrayLength();
        char separator = (whole.Path.Contains('?', StringComparison.Ordinal)) ? '&' : '?';

        string path = $"{whole.Path}{separator}per_page=2000&page=1";
        string body = string.Create(CultureInfo.InvariantCulture, $$$"""{"page":1,"per_page":2000,"total":{{{count}}},"total_pages":1,"links":{"first":"/1","previous":"/1","next":"/1","last":"/1"},"rows":{{{whole.Body}}}}""");
        using RecordedAzuraCastClient recorded = RecordedKit.Answering("GET", path, MediaTypeNames.Application.Json, body);

        AzuraCastPageRequest request = new() { Size = 2000 };

        int read = await call(recorded.Client, request);

        CallAssert.Sent(recorded, HttpMethod.Get, path);
        Assert.Equal(count, read);
    }

    [Theory]
    [MemberData(nameof(PageMethodCases.PageCalls), MemberType = typeof(PageMethodCases))]
    public async Task APageMethodRefusesANullPageAsync(string wholeList, Func<IAzuraCastClient, AzuraCastPageRequest, Task<int>> call)
    {
        ArgumentNullException.ThrowIfNull(call);

        using RecordedAzuraCastClient recorded = RecordedAzuraCastClient.FromFixtures(wholeList);

        await CallAssert.RejectsNullAsync(recorded, "page", async () => await call(recorded.Client, NullArgument.Of<AzuraCastPageRequest>()));
    }
}
