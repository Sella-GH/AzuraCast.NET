using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;
using AzuraCast.Api.Serialization;
using AzuraCast.NET.TestSupport;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Testing;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The log events of a failed answer: their IDs and levels, and that no record holds a host, a query or a key.
/// </summary>
public sealed class ErrorsLogTests
{
    private const string HeaderValue = "FAKE-HEADER-VALUE";

    private static readonly Uri RequestUri = new($"https://{ResponseAnonymiser.Host}/api/station/1?api_key={ErrorsTestSupport.Key}&other=1");

    [Fact]
    public void AnErrorAnswerIsLoggedAtDebug()
    {
        FakeLogger logger = CreateLogger();

        AzuraCastErrorMapper.Create(logger, HttpMethod.Get, RequestUri, HttpStatusCode.NotFound, MediaTypeNames.Application.Json, Encoding.UTF8.GetBytes(RecordedKit.NotFoundBody), retryAfter: null);

        FakeLogRecord record = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(1000, record.Id.Id);
        Assert.Equal("ErrorResponseReceived", record.Id.Name);
        Assert.Equal(LogLevel.Debug, record.Level);
        Assert.Equal("GET /api/station/1 answered 404, error type NotFoundException", record.Message);
        Assert.Null(record.Exception);
    }

    [Fact]
    public void AnErrorAnswerWithoutATypeLogsNoType()
    {
        FakeLogger logger = CreateLogger();

        AzuraCastErrorMapper.Create(logger, HttpMethod.Get, RequestUri, HttpStatusCode.InternalServerError, MediaTypeNames.Application.Json, Encoding.UTF8.GetBytes("null"), retryAfter: null);

        FakeLogRecord record = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(1000, record.Id.Id);
        Assert.Equal("GET /api/station/1 answered 500, error type none", record.Message);
    }

    [Fact]
    public void AnErrorBodyThatIsNotJsonIsLoggedAtWarningBeforeTheErrorAnswer()
    {
        FakeLogger logger = CreateLogger();

        AzuraCastErrorMapper.Create(logger, HttpMethod.Get, RequestUri, HttpStatusCode.BadGateway, MediaTypeNames.Text.Html, Encoding.UTF8.GetBytes("<html>Bad gateway</html>"), retryAfter: null);

        IReadOnlyList<FakeLogRecord> records = logger.Collector.GetSnapshot();
        Assert.Equal(2, records.Count);
        Assert.Equal(1001, records[0].Id.Id);
        Assert.Equal("ResponseNotJson", records[0].Id.Name);
        Assert.Equal(LogLevel.Warning, records[0].Level);
        Assert.Equal("GET /api/station/1 answered 502 with the content type text/html instead of JSON", records[0].Message);
        Assert.Equal(1000, records[1].Id.Id);
        Assert.Equal(LogLevel.Debug, records[1].Level);
    }

    [Fact]
    public void AnErrorAnswerWithoutABodyIsNotLoggedAsNotJson()
    {
        FakeLogger logger = CreateLogger();

        AzuraCastErrorMapper.Create(logger, HttpMethod.Get, RequestUri, HttpStatusCode.InternalServerError, contentType: null, [], retryAfter: null);

        FakeLogRecord record = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(1000, record.Id.Id);
    }

    [Fact]
    public void AnAnswerThatDoesNotFitItsModelIsLoggedAtWarningWithTheException()
    {
        FakeLogger logger = CreateLogger();
        JsonException cause = Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("""{"success":""", AzuraCastJsonContext.Default.AzuraCastStatus));

        AzuraCastExceptionWrapper.CreateDeserialisation(logger, HttpMethod.Get, RequestUri, HttpStatusCode.OK, nameof(AzuraCastStatus), cause);

        FakeLogRecord record = Assert.Single(logger.Collector.GetSnapshot());
        Assert.Equal(1002, record.Id.Id);
        Assert.Equal("DeserialisationFailed", record.Id.Name);
        Assert.Equal(LogLevel.Warning, record.Level);
        Assert.Same(cause, record.Exception);
        Assert.Equal("The answer 200 of GET /api/station/1 does not fit the model AzuraCastStatus", record.Message);
        Assert.Equal("AzuraCastStatus", record.GetStructuredStateValue("ModelName"));
    }

    [Fact]
    public async Task NoRecordHoldsTheHostTheQueryTheKeyOrAHeaderAsync()
    {
        FakeLogger logger = CreateLogger();
        RecordedFixture fixture = new()
        {
            Method = "GET",
            Path = $"/api/station/1?api_key={ErrorsTestSupport.Key}&other=1",
            Status = 502,
            ContentType = MediaTypeNames.Text.Html,
            Headers = new Dictionary<string, string>(StringComparer.Ordinal) { ["X-Echo"] = HeaderValue },
            Body = $"<html>{ResponseAnonymiser.Host} {ErrorsTestSupport.Key} {HeaderValue}</html>"
        };

        await MapAnswerAsync(fixture, logger);

        JsonException cause = new("The JSON is invalid.");
        AzuraCastExceptionWrapper.CreateDeserialisation(logger, HttpMethod.Get, RequestUri, HttpStatusCode.OK, nameof(AzuraCastStatus), cause);
        AzuraCastExceptionWrapper.CreateNotJson(logger, HttpMethod.Get, RequestUri, HttpStatusCode.OK, MediaTypeNames.Text.Html, Encoding.UTF8.GetBytes($"<html>{ErrorsTestSupport.Key}</html>"));

        IReadOnlyList<FakeLogRecord> records = logger.Collector.GetSnapshot();
        Assert.NotEmpty(records);
        Assert.Same(cause, Assert.Single(records, static record => record.Id.Id is 1002).Exception);
        Assert.All(records, AssertRecordHoldsNoSecret);
    }

    private static async Task MapAnswerAsync(RecordedFixture fixture, ILogger logger)
    {
        using RecordedClientHost host = new([fixture]);
        using HttpRequestMessage request = new(HttpMethod.Get, RecordedClientHost.RelativeUri(fixture.Path));
        request.Headers.TryAddWithoutValidation(RecordedAzuraCastClient.KeyHeader, ErrorsTestSupport.Key);
        using HttpResponseMessage response = await host.Client.SendAsync(request, TestContext.Current.CancellationToken);
        await AzuraCastErrorMapper.CreateAsync(response, logger, TimeProvider.System, TestContext.Current.CancellationToken);
    }

    private static void AssertRecordHoldsNoSecret(FakeLogRecord record)
    {
        AssertNoSecret(record.Message);
        foreach (KeyValuePair<string, string?> pair in record.StructuredState ?? [])
        {
            AssertNoSecret(pair.Key);
            AssertNoSecret(pair.Value);
        }
    }

    private static FakeLogger CreateLogger()
        => new(new FakeLogCollector(), AzuraCastLog.CategoryName);

    private static void AssertNoSecret(string? text)
    {
        if (text is null)
            return;

        ErrorsTestSupport.AssertNoKey(text);
        Assert.DoesNotContain(HeaderValue, text, StringComparison.Ordinal);
        Assert.DoesNotContain("other=1", text, StringComparison.Ordinal);
        Assert.DoesNotContain(ResponseAnonymiser.Host, text, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(RecordedAzuraCastClient.KeyHeader, text, StringComparison.OrdinalIgnoreCase);
    }
}
