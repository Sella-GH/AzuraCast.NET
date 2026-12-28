using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

using AzuraCast.NET.TestSupport;

using Xunit;
using Xunit.Sdk;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A table-driven base for error handling: every row serves one response, and the call under test must throw the row's exception.
/// A subclass supplies the rows and the call (SendAsync, which gets a client whose primary handler answers with the row's response),
/// and the handler answers exactly the request of RequestMethod and RequestPath.
/// </summary>
public abstract class ErrorMatrixTests
{
    internal const string DefaultRequestPath = "/api/matrix";

    protected virtual string RequestMethod
        => "GET";

    protected virtual string RequestPath
        => DefaultRequestPath;

    private protected abstract IReadOnlyList<ErrorMatrixRow> Rows { get; }

    [Fact]
    public async Task EveryRowThrowsTheExpectedExceptionAsync()
    {
        Assert.NotEmpty(Rows);

        List<string> failures = await CheckRowsAsync();

        Assert.True(failures.Count is 0, string.Join(Environment.NewLine, failures));
    }

    protected abstract Task SendAsync(HttpClient client);

    private async Task<List<string>> CheckRowsAsync()
    {
        List<string> failures = [];
        foreach (ErrorMatrixRow row in Rows)
        {
            string? failure = await CheckRowAsync(row);
            if (failure is not null)
                failures.Add($"{row.Name}: {failure}");
        }

        return failures;
    }

    private async Task<string?> CheckRowAsync(ErrorMatrixRow row)
    {
        using RecordedClientHost host = new([RecordedFixture.Create(RequestMethod, RequestPath, row.Status, row.ContentType, row.Body)]);

        Exception? thrown = await Record.ExceptionAsync(async () => await SendAsync(host.Client));
        if (row.ExpectedException is null)
            return (thrown is null) ? null : $"expected no exception, got {thrown.GetType().Name}";

        if (thrown is null)
            return $"expected {row.ExpectedException.Name}, nothing was thrown";

        if (thrown.GetType() != row.ExpectedException)
            return $"expected {row.ExpectedException.Name}, got {thrown.GetType().Name}";

        try
        {
            row.AssertException?.Invoke(thrown);
        }
        catch (XunitException exception)
        {
            return exception.Message;
        }

        return null;
    }
}
