using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using Xunit;
using Xunit.Sdk;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Proves the error-matrix harness against the framework's own check. The tests of the library's exceptions fill their own table.
/// </summary>
public class EnsureSuccessStatusCodeErrorMatrixTests : ErrorMatrixTests
{
    private protected override IReadOnlyList<ErrorMatrixRow> Rows { get; } =
    [
        new("ok", 200, MediaTypeNames.Application.Json, "{}", expectedException: null)
    ];

    [Fact]
    public async Task TheHarnessFailsForARowThatDoesNotMatchAsync()
    {
        WrongExpectationMatrix matrix = new();

        await Assert.ThrowsAnyAsync<XunitException>(matrix.EveryRowThrowsTheExpectedExceptionAsync);
    }

    protected override async Task SendAsync(HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);

        using HttpResponseMessage response = await client.GetAsync(RecordedClientHost.RelativeUri(RequestPath), TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
    }
}
