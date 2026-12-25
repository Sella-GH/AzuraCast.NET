using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.NET.Tests.Stations.Media;

/// <summary>
/// A server that reads the body of an upload to its end without keeping it and answers that the record was created.
/// </summary>
internal sealed class FakeStationMediaUploadSink : HttpMessageHandler
{
    private const string Created = """{"success":true,"message":"Record created successfully.","formatted_message":"Record created successfully."}""";

    /// <summary>
    /// Gets the number of body bytes that the server has read.
    /// </summary>
    public long BytesRead { get; private set; }

    /// <summary>
    /// Gets the number of requests whose body the server has read.
    /// </summary>
    public int Requests { get; private set; }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Content is not null)
        {
            FakeStationMediaUploadCountingStream body = new();
            await using (body.ConfigureAwait(false))
            {
                await request.Content.CopyToAsync(body, cancellationToken).ConfigureAwait(false);
                BytesRead += body.BytesWritten;
                Requests++;
            }
        }

        HttpResponseMessage response = FakeHttpHandler.Json(Created);
        response.RequestMessage = request;
        return response;
    }
}
