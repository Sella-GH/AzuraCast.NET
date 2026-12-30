using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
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
    public async Task StationNotFoundIsANotFoundExceptionAsync()
    {
        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(FixtureFiles.Read("station-not-found"), NullLoggerFactory.Instance);

        AzuraCastNotFoundException notFound = Assert.IsType<AzuraCastNotFoundException>(exception);
        Assert.Equal(HttpMethod.Get, notFound.Method);
        Assert.Equal("/api/station/99999", notFound.RequestPath);
        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        Assert.Equal("NotFoundException", notFound.ErrorType);
        Assert.Equal(404L, notFound.ErrorCode);
        Assert.Equal("Station not found.", notFound.FormattedMessage);
        Assert.Equal("GET /api/station/99999 answered 404 (NotFoundException): Station not found.", notFound.Message);
        Assert.Equal("NotFoundException", notFound.ExtraData["class"].GetString());
    }

    [Theory]
    [InlineData("admin-settings-without-key")]
    [InlineData("admin-settings-wrong-key")]
    public async Task ARejectedKeyIsAnAuthenticationExceptionAsync(string fileName)
    {
        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(FixtureFiles.Read(fileName), NullLoggerFactory.Instance);

        AzuraCastAuthenticationException authentication = Assert.IsType<AzuraCastAuthenticationException>(exception);
        Assert.Equal(HttpStatusCode.Forbidden, authentication.StatusCode);
        Assert.Equal("NotLoggedInException", authentication.ErrorType);
        Assert.Equal("GET /api/admin/settings answered 403 (NotLoggedInException): You must be logged in to access this page.", authentication.Message);
    }

    [Fact]
    public async Task AValidationErrorCarriesTheMessagesOfItsFieldsAsync()
    {
        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(FixtureFiles.Read("admin-stations-validation"), NullLoggerFactory.Instance);

        AzuraCastValidationException validation = Assert.IsType<AzuraCastValidationException>(exception);
        Assert.Equal(HttpMethod.Post, validation.Method);
        Assert.Equal("/api/admin/stations", validation.RequestPath);
        Assert.Equal(HttpStatusCode.BadRequest, validation.StatusCode);
        Assert.Equal("ValidationException", validation.ErrorType);
        Assert.Equal(["name", "short_name"], [.. validation.FieldMessages.Keys]);
        Assert.Equal(["This value should not be blank."], validation.FieldMessages["name"]);
        Assert.Equal(["This value should not be blank."], validation.FieldMessages["short_name"]);
        Assert.DoesNotContain("c1051bb4", string.Join(' ', validation.FieldMessages["name"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task AnInvalidEnumValueIsAValidationExceptionAsync()
    {
        AzuraCastApiException exception = await ErrorsTestSupport.MapAsync(FixtureFiles.Read("station-1-playlist-invalid-enum"), NullLoggerFactory.Instance);

        AzuraCastValidationException validation = Assert.IsType<AzuraCastValidationException>(exception);
        Assert.Equal(HttpMethod.Put, validation.Method);
        Assert.Equal("/api/station/1/playlist/1", validation.RequestPath);
        Assert.Equal(HttpStatusCode.InternalServerError, validation.StatusCode);
        Assert.Equal("NotNormalizableValueException", validation.ErrorType);
        Assert.Contains("The data must be one of the following values", validation.Message, StringComparison.Ordinal);
        Assert.Empty(validation.FieldMessages);
    }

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
