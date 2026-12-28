using System;
using System.Net.Http;
using System.Net.Mime;
using System.Threading.Tasks;

using AzuraCast.Api;
using AzuraCast.Api.Errors;
using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Checks the one request that a recorded client sent, and the arguments and the answers that a call rejects.
/// </summary>
internal static class CallAssert
{
    private static readonly string?[] BadPathValues = [null, string.Empty, ".", ".."];

    /// <summary>
    /// Requires that the client sent exactly one request, of the method and the path with query, and returns it.
    /// </summary>
    /// <param name="recorded">The recorded client.</param>
    /// <param name="method">The expected HTTP method.</param>
    /// <param name="pathAndQuery">The expected path with its query.</param>
    /// <returns>The request.</returns>
    public static RecordedRequest Sent(RecordedAzuraCastClient recorded, HttpMethod method, string pathAndQuery)
    {
        RecordedRequest sent = Assert.Single(recorded.Handler.ReceivedRequests());
        Assert.Equal(method, sent.Method);
        Assert.Equal(pathAndQuery, sent.Uri?.PathAndQuery);
        return sent;
    }

    /// <summary>
    /// Requires that a received request is a multipart form that carries a file part of the name and the file name, and the content when it is given.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="fileName">The expected file name of the part.</param>
    /// <param name="content">The text that the part carries, or <see langword="null"/> to skip the check.</param>
    /// <param name="partName">The expected name of the part.</param>
    public static void AssertMultipartFile(RecordedRequest request, string fileName, string? content = null, string partName = "file")
    {
        ArgumentNullException.ThrowIfNull(request);

        Assert.StartsWith(MediaTypeNames.Multipart.FormData, Assert.Single(request.Headers["Content-Type"]), StringComparison.Ordinal);
        Assert.NotNull(request.Body);
        Assert.Contains($"name={partName}; filename=\"{fileName}\"", request.Body, StringComparison.Ordinal);
        if (content is not null)
            Assert.Contains(content, request.Body, StringComparison.Ordinal);
    }

    /// <summary>
    /// Tells whether a received request carries the header of the API key.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns><see langword="true"/> when the request has the header.</returns>
    public static bool SentKey(RecordedRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return request.Headers.ContainsKey(RecordedAzuraCastClient.KeyHeader);
    }

    /// <summary>
    /// Requires that a received request carries exactly the key of the recorded client.
    /// </summary>
    /// <param name="request">The request.</param>
    public static void AssertSentKey(RecordedRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        Assert.Equal(RecordedAzuraCastClient.Key, Assert.Single(request.Headers[RecordedAzuraCastClient.KeyHeader]));
    }

    /// <summary>
    /// Requires that a call with an invalid string, such as a path value that is a dot segment or a file name of white space, throws for the parameter and sends nothing.
    /// </summary>
    /// <param name="recorded">The recorded client.</param>
    /// <param name="paramName">The name of the parameter that gets the value.</param>
    /// <param name="value">The value.</param>
    /// <param name="call">The call, which gets the value.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static async Task RejectsStringAsync(RecordedAzuraCastClient recorded, string paramName, string? value, Func<string, Task> call)
    {
        ArgumentNullException.ThrowIfNull(call);

        string argument = value ?? NullArgument.Of<string>();
        await AssertRejectedAsync(recorded, paramName, value is null, async () => await call(argument));
    }

    /// <summary>
    /// Requires that a call rejects every value that cannot be a path segment, with the exception of its parameter and before it sends a request.
    /// </summary>
    /// <param name="recorded">The recorded client that the method belongs to.</param>
    /// <param name="paramName">The name of the parameter that takes the value.</param>
    /// <param name="call">The call, which gets the value.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static async Task RejectsPathValueAsync(RecordedAzuraCastClient recorded, string paramName, Func<string, Task> call)
    {
        foreach (string? value in BadPathValues)
        {
            await RejectsStringAsync(recorded, paramName, value, call);
        }
    }

    /// <summary>
    /// Requires that a call whose argument is null throws for the parameter and sends nothing.
    /// </summary>
    /// <param name="recorded">The recorded client.</param>
    /// <param name="paramName">The name of the parameter that is null.</param>
    /// <param name="call">The call.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static async Task RejectsNullAsync(RecordedAzuraCastClient recorded, string paramName, Func<Task> call)
        => await AssertRejectedAsync(recorded, paramName, isNull: true, call);

    /// <summary>
    /// Requires that a call whose request the server answers with the recorded error for a missing record throws the not-found exception.
    /// </summary>
    /// <param name="recorded">The name of the committed fixture that holds the answer of the server to the request of the call.</param>
    /// <param name="call">The call, which gets the client.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static async Task RejectsMissingAsync(string recorded, Func<IAzuraCastClient, Task> call)
    {
        ArgumentNullException.ThrowIfNull(call);

        using RecordedAzuraCastClient client = RecordedAzuraCastClient.FromFixtures(recorded);
        await Assert.ThrowsAsync<AzuraCastNotFoundException>(async () => await call(client.Client));
    }

    /// <summary>
    /// Requires that a call whose request the server answers with the recorded error for a key without the permission throws the permission exception.
    /// </summary>
    /// <param name="recorded">The name of the committed fixture that holds the answer of the server to the request of the call.</param>
    /// <param name="call">The call, which gets the client.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static async Task RejectsDeniedAsync(string recorded, Func<IAzuraCastClient, Task> call)
    {
        ArgumentNullException.ThrowIfNull(call);

        using RecordedAzuraCastClient client = RecordedAzuraCastClient.FromFixtures(recorded);
        await Assert.ThrowsAsync<AzuraCastPermissionDeniedException>(async () => await call(client.Client));
    }

    /// <summary>
    /// Requires that a call whose request the server answers with the recorded error for a station without the feature throws the unsupported exception.
    /// </summary>
    /// <param name="recorded">The name of the committed fixture that holds the answer of the server to the request of the call.</param>
    /// <param name="call">The call, which gets the client.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public static async Task RejectsUnsupportedAsync(string recorded, Func<IAzuraCastClient, Task> call)
    {
        ArgumentNullException.ThrowIfNull(call);

        using RecordedAzuraCastClient client = RecordedAzuraCastClient.FromFixtures(recorded);
        await Assert.ThrowsAsync<AzuraCastStationUnsupportedException>(async () => await call(client.Client));
    }

    private static async Task AssertRejectedAsync(RecordedAzuraCastClient recorded, string paramName, bool isNull, Func<Task> call)
    {
        ArgumentNullException.ThrowIfNull(recorded);

        ArgumentException exception = (isNull)
            ? await Assert.ThrowsAsync<ArgumentNullException>(call)
            : await Assert.ThrowsAsync<ArgumentException>(call);

        Assert.Equal(paramName, exception.ParamName);
        Assert.Empty(recorded.Handler.ReceivedRequests());
    }
}
