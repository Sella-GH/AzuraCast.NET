using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;
using Xunit.Sdk;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The error matrix of the library: every row serves one answer and the mapper's exception must match.
/// </summary>
public class ErrorsMapperMatrixTests : ErrorMatrixTests
{
    private protected override IReadOnlyList<ErrorMatrixRow> Rows { get; } =
    [
        new("404 NotFoundException", 404, MediaTypeNames.Application.Json, """{"code":404,"type":"NotFoundException","message":"Station not found.","formatted_message":"Station not found.","extra_data":{"class":"NotFoundException"},"success":false}""", typeof(AzuraCastNotFoundException), Expect(HttpStatusCode.NotFound, "NotFoundException", "Station not found.")),
        new("404 type Error", 404, MediaTypeNames.Application.Json, """{"code":404,"type":"Error","message":"Record not found.","formatted_message":"Record not found.","extra_data":[],"success":false}""", typeof(AzuraCastNotFoundException), Expect(HttpStatusCode.NotFound, "Error", "Record not found.")),
        new("403 PermissionDeniedException", 403, MediaTypeNames.Application.Json, """{"code":403,"type":"PermissionDeniedException","message":"You do not have permission to access this portion of the site.","formatted_message":"You do not have permission to access this portion of the site.","extra_data":[],"success":false}""", typeof(AzuraCastPermissionDeniedException), Expect(HttpStatusCode.Forbidden, "PermissionDeniedException", "You do not have permission")),
        new("403 NotLoggedInException", 403, MediaTypeNames.Application.Json, """{"code":403,"type":"NotLoggedInException","message":"You must be logged in to access this page.","formatted_message":"You must be logged in to access this page.","extra_data":[],"success":false}""", typeof(AzuraCastAuthenticationException), Expect(HttpStatusCode.Forbidden, "NotLoggedInException", "You must be logged in")),
        new("401", 401, MediaTypeNames.Application.Json, """{"code":401,"type":"Error","message":"Invalid API key.","formatted_message":"Invalid API key.","extra_data":[],"success":false}""", typeof(AzuraCastAuthenticationException), Expect(HttpStatusCode.Unauthorized, "Error", "Invalid API key.")),
        new("400 ValidationException", 400, MediaTypeNames.Application.Json, """{"code":400,"type":"ValidationException","message":"Object(App\\Entity\\Station).name:\n    This value should not be blank. (code c1051bb4-d103-4f74-8988-acbcafc7fdc3)\n","formatted_message":"x","extra_data":[],"success":false}""", typeof(AzuraCastValidationException), static exception =>
        {
            Expect(HttpStatusCode.BadRequest, "ValidationException", "This value should not be blank.")(exception);
            AzuraCastValidationException validation = Assert.IsType<AzuraCastValidationException>(exception);
            Assert.Equal(["This value should not be blank."], validation.FieldMessages["name"]);
        }),
        new("400 in the Api_Status shape", 400, MediaTypeNames.Application.Json, """{"success":false,"message":"The station is not configured.","formatted_message":"The station is not configured."}""", typeof(AzuraCastValidationException), static exception =>
        {
            Expect(HttpStatusCode.BadRequest, errorType: null, "The station is not configured.")(exception);
            AzuraCastException error = Assert.IsType<AzuraCastException>(exception, exactMatch: false);
            Assert.Null(error.ErrorCode);
            Assert.Equal("The station is not configured.", error.FormattedMessage);
            Assert.Null(error.ContentType);
        }),
        new("429 without Retry-After", 429, MediaTypeNames.Application.Json, """{"success":false,"message":"Too many requests.","formatted_message":"Too many requests."}""", typeof(AzuraCastRateLimitException), static exception =>
        {
            Expect(HttpStatusCode.TooManyRequests, errorType: null, "Too many requests.")(exception);
            Assert.Null(Assert.IsType<AzuraCastRateLimitException>(exception).RetryAfter);
        }),
        new("500 StationUnsupportedException", 500, MediaTypeNames.Application.Json, """{"code":500,"type":"StationUnsupportedException","message":"This feature is not supported by this station.","formatted_message":"x","extra_data":[],"success":false}""", typeof(AzuraCastStationUnsupportedException), Expect(HttpStatusCode.InternalServerError, "StationUnsupportedException", "not supported by this station")),
        new("500 NotNormalizableValueException", 500, MediaTypeNames.Application.Json, """{"code":500,"type":"NotNormalizableValueException","message":"The data must be one of the following values: \"default\", \"custom\"","formatted_message":"x","extra_data":[],"success":false}""", typeof(AzuraCastValidationException), Expect(HttpStatusCode.InternalServerError, "NotNormalizableValueException", "must be one of the following values")),
        new("500 other type", 500, MediaTypeNames.Application.Json, """{"code":500,"type":"Exception","message":"Something broke.","formatted_message":"x","extra_data":{"class":"Exception"},"success":false}""", typeof(AzuraCastServerException), Expect(HttpStatusCode.InternalServerError, "Exception", "Something broke.")),
        new("405 HttpMethodNotAllowedException", 405, MediaTypeNames.Application.Json, """{"code":405,"type":"HttpMethodNotAllowedException","message":"Method not allowed.","formatted_message":"x","extra_data":[],"success":false}""", typeof(AzuraCastApiException), Expect(HttpStatusCode.MethodNotAllowed, "HttpMethodNotAllowedException", "Method not allowed.")),
        new("422 other 4xx", 422, MediaTypeNames.Application.Json, """{"code":422,"type":"Error","message":"Cannot process.","formatted_message":"x","extra_data":[],"success":false}""", typeof(AzuraCastApiException), Expect(HttpStatusCode.UnprocessableEntity, "Error", "Cannot process.")),
        new("extra_data is an empty array", 500, MediaTypeNames.Application.Json, """{"code":500,"type":"Error","message":"Boom.","formatted_message":"x","extra_data":[],"success":false}""", typeof(AzuraCastServerException), static exception =>
        {
            Expect(HttpStatusCode.InternalServerError, "Error", "Boom.")(exception);
            Assert.Empty(Assert.IsType<AzuraCastException>(exception, exactMatch: false).ExtraData);
        }),
        new("502 HTML page", 502, MediaTypeNames.Text.Html, "<html><body><h1>502 Bad Gateway</h1></body></html>", typeof(AzuraCastServerException), static exception =>
        {
            Expect(HttpStatusCode.BadGateway, errorType: null, messagePart: null)(exception);
            AzuraCastException error = Assert.IsType<AzuraCastException>(exception, exactMatch: false);
            Assert.Equal(MediaTypeNames.Text.Html, error.ContentType);
            Assert.Equal("<html><body><h1>502 Bad Gateway</h1></body></html>", error.ResponseExcerpt);
            Assert.DoesNotContain("<html>", error.Message, StringComparison.Ordinal);
        }),
        new("500 without body and content type", 500, contentType: null, body: null, typeof(AzuraCastServerException), static exception =>
        {
            Expect(HttpStatusCode.InternalServerError, errorType: null, messagePart: null)(exception);
            Assert.Null(Assert.IsType<AzuraCastException>(exception, exactMatch: false).ResponseExcerpt);
        }),
        new("500 JSON body null", 500, MediaTypeNames.Application.Json, "null", typeof(AzuraCastServerException), static exception =>
        {
            Expect(HttpStatusCode.InternalServerError, errorType: null, messagePart: null)(exception);
            Assert.Null(Assert.IsType<AzuraCastException>(exception, exactMatch: false).FormattedMessage);
        }),
        new("500 JSON empty body", 500, MediaTypeNames.Application.Json, string.Empty, typeof(AzuraCastServerException), Expect(HttpStatusCode.InternalServerError, errorType: null, messagePart: null)),
        new("500 JSON of neither shape", 500, MediaTypeNames.Application.Json, """{"unexpected":true}""", typeof(AzuraCastServerException), Expect(HttpStatusCode.InternalServerError, errorType: null, messagePart: null)),
        new("400 Flow upload as text labelled text/html", 400, MediaTypeNames.Text.Html, "Error: File size of 5242880 bytes exceeds the limit.", typeof(AzuraCastValidationException), static exception =>
        {
            Expect(HttpStatusCode.BadRequest, errorType: null, messagePart: null)(exception);
            AzuraCastException error = Assert.IsType<AzuraCastException>(exception, exactMatch: false);
            Assert.DoesNotContain("File size", error.Message, StringComparison.Ordinal);
            Assert.Equal(MediaTypeNames.Text.Html, error.ContentType);
            Assert.Equal("Error: File size of 5242880 bytes exceeds the limit.", error.ResponseExcerpt);
        })
    ];

    /// <summary>
    /// Proves that a row of the matrix can fail at all.
    /// </summary>
    [Fact]
    public async Task ARowThatExpectsAnotherExceptionFailsAsync()
    {
        WrongExpectationMatrix matrix = new();

        await Assert.ThrowsAnyAsync<XunitException>(matrix.EveryRowThrowsTheExpectedExceptionAsync);
    }

    protected override async Task SendAsync(HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);

        using HttpResponseMessage response = await client.GetAsync(RecordedClientHost.RelativeUri(RequestPath), TestContext.Current.CancellationToken);
        throw await AzuraCastErrorMapper.CreateAsync(response, NullLoggerFactory.Instance, TimeProvider.System, TestContext.Current.CancellationToken);
    }

    private static Action<Exception> Expect(HttpStatusCode status, string? errorType, string? messagePart)
        => exception =>
        {
            AzuraCastException error = Assert.IsType<AzuraCastException>(exception, exactMatch: false);
            Assert.Equal(HttpMethod.Get, error.Method);
            Assert.Equal(DefaultRequestPath, error.RequestPath);
            Assert.Equal(status, error.StatusCode);
            Assert.Equal(errorType, error.ErrorType);
            string expectedStart = (errorType is null)
                ? $"GET {DefaultRequestPath} answered {status:D}"
                : $"GET {DefaultRequestPath} answered {status:D} ({errorType})";

            Assert.StartsWith(expectedStart, error.Message, StringComparison.Ordinal);
            Assert.Contains(messagePart ?? string.Empty, error.Message, StringComparison.Ordinal);
            Assert.DoesNotContain(';', error.Message);
        };
}
