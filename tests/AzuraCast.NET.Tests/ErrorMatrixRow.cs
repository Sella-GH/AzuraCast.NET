using System;

namespace AzuraCast.NET.Tests;

/// <summary>
/// One row of an error matrix: what the server answers and what the client must throw for it.
/// </summary>
/// <param name="name">A name that identifies the row in a failure message.</param>
/// <param name="status">The HTTP status code of the response.</param>
/// <param name="contentType">The content type of the response, or <see langword="null"/> for none.</param>
/// <param name="body">The response text, or <see langword="null"/> for no body.</param>
/// <param name="expectedException">The exact type of the exception, or <see langword="null"/> when the call must succeed.</param>
/// <param name="assertException">Further assertions on the exception, or <see langword="null"/> for none.</param>
internal sealed class ErrorMatrixRow(string name, int status, string? contentType, string? body, Type? expectedException, Action<Exception>? assertException = null)
{
    public string Name { get; } = name;
    public int Status { get; } = status;
    public string? ContentType { get; } = contentType;
    public string? Body { get; } = body;
    public Type? ExpectedException { get; } = expectedException;
    public Action<Exception>? AssertException { get; } = assertException;
}
