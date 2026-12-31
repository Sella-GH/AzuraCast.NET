using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// Maps the error answers that a local AzuraCast gave, which keep the quirks of the real server.
/// </summary>
public sealed class ErrorsRecordedFixtureTests
{
    [Fact]
    public async Task EveryRecordedErrorFixtureMapsToAnExceptionAsync()
    {
        RecordedFixture[] fixtures = [.. FixtureStore.ReadAll(FixtureFiles.Directory).Where(static fixture => fixture.Status is >= 400)];

        List<AzuraCastApiException> exceptions = await MapAllAsync(fixtures);

        Assert.Equal(fixtures.Select(static fixture => fixture.Status.ToString(CultureInfo.InvariantCulture)), exceptions.Select(static exception => $"{exception.StatusCode:D}"), StringComparer.Ordinal);
        Assert.True(exceptions.Count is >= 5, "Expected at least five error fixtures.");
    }

    private static async Task<List<AzuraCastApiException>> MapAllAsync(IReadOnlyList<RecordedFixture> fixtures)
    {
        List<AzuraCastApiException> exceptions = [];
        foreach (RecordedFixture fixture in fixtures)
        {
            exceptions.Add(await ErrorsTestSupport.MapAsync(fixture, NullLoggerFactory.Instance));
        }

        return exceptions;
    }
}
