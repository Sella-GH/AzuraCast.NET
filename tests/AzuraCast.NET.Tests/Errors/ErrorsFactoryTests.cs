using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text.Json;

using AzuraCast.Api.Errors;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The creation of the exception of a kind from what the mapper found out.
/// </summary>
public sealed class ErrorsFactoryTests
{
    [Theory]
    [InlineData("Api", typeof(AzuraCastApiException))]
    [InlineData("Validation", typeof(AzuraCastValidationException))]
    [InlineData("Authentication", typeof(AzuraCastAuthenticationException))]
    [InlineData("PermissionDenied", typeof(AzuraCastPermissionDeniedException))]
    [InlineData("NotFound", typeof(AzuraCastNotFoundException))]
    [InlineData("RateLimit", typeof(AzuraCastRateLimitException))]
    [InlineData("StationUnsupported", typeof(AzuraCastStationUnsupportedException))]
    [InlineData("Server", typeof(AzuraCastServerException))]
    public void EveryKindCarriesEverySharedProperty(string kindName, Type expected)
    {
        Dictionary<string, JsonElement> extraData = new(StringComparer.Ordinal) { ["class"] = JsonElement.Parse("\"Error\"") };
        AzuraCastErrorDetails details = new()
        {
            Kind = Enum.Parse<AzuraCastErrorKind>(kindName),
            Message = "The message.",
            Method = HttpMethod.Put,
            RequestPath = "/api/station/1",
            StatusCode = HttpStatusCode.Conflict,
            ErrorType = "SomeException",
            ErrorCode = 409L,
            FormattedMessage = "<b>Formatted.</b>",
            ExtraData = extraData,
            ContentType = MediaTypeNames.Text.Html,
            ResponseExcerpt = "The excerpt.",
            RetryAfter = TimeSpan.FromSeconds(7)
        };

        AzuraCastApiException exception = AzuraCastApiExceptionFactory.Create(details);

        Assert.IsType(expected, exception);
        Assert.Equal("The message.", exception.Message);
        Assert.Equal(HttpMethod.Put, exception.Method);
        Assert.Equal("/api/station/1", exception.RequestPath);
        Assert.Equal(HttpStatusCode.Conflict, exception.StatusCode);
        Assert.Equal("SomeException", exception.ErrorType);
        Assert.Equal(409L, exception.ErrorCode);
        Assert.Equal("<b>Formatted.</b>", exception.FormattedMessage);
        Assert.Same(extraData, exception.ExtraData);
        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
        Assert.Equal("The excerpt.", exception.ResponseExcerpt);
    }

    [Fact]
    public void ARateLimitCarriesTheRetryAfter()
    {
        AzuraCastErrorDetails details = Details(AzuraCastErrorKind.RateLimit) with { RetryAfter = TimeSpan.FromSeconds(7) };

        AzuraCastRateLimitException exception = Assert.IsType<AzuraCastRateLimitException>(AzuraCastApiExceptionFactory.Create(details));

        Assert.Equal(TimeSpan.FromSeconds(7), exception.RetryAfter);
    }

    [Fact]
    public void AValidationErrorCarriesTheFieldMessages()
    {
        AzuraCastErrorDetails details = Details(AzuraCastErrorKind.Validation) with { ServerMessage = "name:\n    Missing.\n" };

        AzuraCastValidationException exception = Assert.IsType<AzuraCastValidationException>(AzuraCastApiExceptionFactory.Create(details));

        Assert.Equal("Missing.", Assert.Single(exception.FieldMessages["name"]));
    }

    private static AzuraCastErrorDetails Details(AzuraCastErrorKind kind)
        => new()
        {
            Kind = kind,
            Message = "The message.",
            Method = HttpMethod.Get,
            RequestPath = "/api/x",
            StatusCode = HttpStatusCode.BadRequest,
            ExtraData = new Dictionary<string, JsonElement>(StringComparer.Ordinal)
        };
}
