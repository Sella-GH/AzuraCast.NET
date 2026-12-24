using System;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// One part of a multipart body that a fake server received.
/// </summary>
internal sealed record class HttpFormPart
{
    public required string Name { get; init; }
    public string? FileName { get; init; }
    public string? ContentType { get; init; }
    public required ReadOnlyMemory<byte> Data { get; init; }
}
