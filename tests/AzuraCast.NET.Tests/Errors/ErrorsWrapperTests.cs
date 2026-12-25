using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Mime;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.Api.Serialization;
using AzuraCast.NET.Testing;

using Microsoft.Extensions.Logging.Abstractions;

using Xunit;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The wrapping of what the network, the resolver and the JSON reader throw.
/// </summary>
public sealed class ErrorsWrapperTests
{
    private static readonly Uri RequestUri = new($"https://{ResponseAnonymiser.Host}/api/station/1?api_key=fake");

    [Fact]
    public async Task AnHttpRequestExceptionBecomesATransportExceptionAsync()
    {
        HttpRequestException cause = new("The connection was refused.");
        using FakeHttpHandler stubHandler = new((_, _) => throw cause);
        using HttpClient client = new(stubHandler, disposeHandler: false);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await SendThroughAsync(client, TestContext.Current.CancellationToken));

        Assert.Same(cause, exception.InnerException);
        Assert.Equal(HttpMethod.Get, exception.Method);
        Assert.Equal("/api/station/1", exception.RequestPath);
        Assert.Null(exception.StatusCode);
        Assert.Equal("GET /api/station/1 got no answer, because the connection failed.", exception.Message);
    }

    [Fact]
    public async Task ATimeoutThatIsNotTheCallersBecomesATransportExceptionAsync()
    {
        using FakeHttpHandler stubHandler = new(static (_, _) => throw new TaskCanceledException("The request was canceled due to the configured HttpClient.Timeout.", new TimeoutException()));
        using HttpClient client = new(stubHandler, disposeHandler: false);

        AzuraCastTransportException exception = await Assert.ThrowsAsync<AzuraCastTransportException>(async () => await SendThroughAsync(client, TestContext.Current.CancellationToken));

        Assert.IsType<TaskCanceledException>(exception.InnerException);
        Assert.Equal("GET /api/station/1 got no answer, because the request timed out.", exception.Message);
    }

    [Fact]
    public void ThePredicatesTellTheFailuresApart()
    {
        CancellationToken cancelled = new(canceled: true);

        Assert.True(AzuraCastExceptionWrapper.IsTransportFailure(new HttpRequestException(), CancellationToken.None));
        Assert.True(AzuraCastExceptionWrapper.IsTransportFailure(new IOException(), CancellationToken.None));
        Assert.True(AzuraCastExceptionWrapper.IsTransportFailure(new HttpIOException(HttpRequestError.ResponseEnded), CancellationToken.None));
        Assert.True(AzuraCastExceptionWrapper.IsTransportFailure(new HttpProtocolException(8, "Reset.", innerException: null), CancellationToken.None));
        Assert.True(AzuraCastExceptionWrapper.IsTransportFailure(new TaskCanceledException(), CancellationToken.None));
        Assert.True(AzuraCastExceptionWrapper.IsTransportFailure(new OperationCanceledException(), CancellationToken.None));
        Assert.False(AzuraCastExceptionWrapper.IsTransportFailure(new OperationCanceledException(cancelled), in cancelled));
        Assert.False(AzuraCastExceptionWrapper.IsTransportFailure(new TaskCanceledException(), in cancelled));
        Assert.True(AzuraCastExceptionWrapper.IsTransportFailure(new HttpRequestException(), in cancelled));
        Assert.False(AzuraCastExceptionWrapper.IsTransportFailure(new InvalidOperationException(), CancellationToken.None));
        Assert.False(AzuraCastExceptionWrapper.IsTransportFailure(new JsonException(), CancellationToken.None));
    }

    [Fact]
    public void AJsonExceptionBecomesAResponseFormatException()
    {
        JsonException cause = Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("{\"success\":", AzuraCastJsonContext.Default.AzuraCastStatus));

        AzuraCastResponseFormatException exception = AzuraCastExceptionWrapper.CreateDeserialisation(NullLogger.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.OK, nameof(AzuraCastStatus), cause);

        Assert.Same(cause, exception.InnerException);
        Assert.Equal(HttpStatusCode.OK, exception.StatusCode);
        Assert.Equal("GET /api/station/1 answered 200 with a body that does not fit AzuraCastStatus.", exception.Message);
    }

    [Fact]
    public void ASuccessBodyThatIsNotJsonBecomesAResponseFormatException()
    {
        byte[] body = Encoding.UTF8.GetBytes("<html>\n  <body>Maintenance</body></html>");

        AzuraCastResponseFormatException exception = AzuraCastExceptionWrapper.CreateNotJson(NullLogger.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.OK, MediaTypeNames.Text.Html, body);

        Assert.Null(exception.InnerException);
        Assert.Equal(MediaTypeNames.Text.Html, exception.ContentType);
        Assert.Equal("<html> <body>Maintenance</body></html>", exception.ResponseExcerpt);
        Assert.Equal("GET /api/station/1 answered 200 with text/html instead of JSON.", exception.Message);
    }

    [Fact]
    public void ASuccessBodyWithoutAContentTypeIsDescribedAsSuch()
    {
        AzuraCastResponseFormatException exception = AzuraCastExceptionWrapper.CreateNotJson(NullLogger.Instance, HttpMethod.Get, RequestUri, HttpStatusCode.OK, contentType: null, []);

        Assert.Null(exception.ContentType);
        Assert.Null(exception.ResponseExcerpt);
        Assert.Equal("GET /api/station/1 answered 200 with no content type instead of JSON.", exception.Message);
    }

    [Fact]
    public void AResolverFailureBecomesAConnectionException()
    {
        InvalidOperationException cause = new("No connection is configured.");
        CancellationToken cancelled = new(canceled: true);

        Assert.True(AzuraCastExceptionWrapper.IsResolverFailure(cause, CancellationToken.None));
        Assert.True(AzuraCastExceptionWrapper.IsResolverFailure(new OperationCanceledException(), CancellationToken.None));
        Assert.False(AzuraCastExceptionWrapper.IsResolverFailure(new OperationCanceledException(cancelled), in cancelled));
        Assert.False(AzuraCastExceptionWrapper.IsResolverFailure(new AzuraCastException("Already wrapped."), CancellationToken.None));

        AzuraCastConnectionException exception = AzuraCastExceptionWrapper.CreateConnection(cause);

        Assert.Same(cause, exception.InnerException);
        Assert.Equal("The connection resolver failed to supply a connection.", exception.Message);
    }

    private static async Task SendThroughAsync(HttpClient client, CancellationToken cancellationToken)
    {
        using HttpRequestMessage request = new(HttpMethod.Get, RequestUri);
        try
        {
            using HttpResponseMessage response = await client.SendAsync(request, cancellationToken);
        }
        catch (Exception exception) when (AzuraCastExceptionWrapper.IsTransportFailure(exception, in cancellationToken))
        {
            throw AzuraCastExceptionWrapper.CreateTransport(request.Method, RequestUri, exception);
        }
    }
}
