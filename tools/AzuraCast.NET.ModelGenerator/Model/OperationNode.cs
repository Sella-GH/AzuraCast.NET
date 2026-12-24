using System.Collections.Generic;

namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// The request description of one operation, as the generator writes it.
/// </summary>
internal sealed record class OperationNode
{
    public required string OperationId { get; init; }

    /// <summary>
    /// The name of the member that holds the description: the operation ID with a capital first letter.
    /// </summary>
    public required string MemberName { get; init; }

    /// <summary>
    /// The HTTP method in upper case.
    /// </summary>
    public required string Method { get; init; }
    public required string PathTemplate { get; init; }
    public required string Summary { get; init; }

    /// <summary>
    /// The folder of the area (the tag of the operation), relative to the library project.
    /// </summary>
    public required string Folder { get; init; }
    public required OperationScope Scope { get; init; }
    public required bool SendsApiKey { get; init; }
    public required IReadOnlyList<ParameterNode> Parameters { get; init; }
    public required BodyKind BodyKind { get; init; }

    /// <summary>
    /// The request type of a JSON body, otherwise <see langword="null"/>.
    /// </summary>
    public string? BodyTypeName { get; init; }
    public IReadOnlyList<FormPartNode> FormParts { get; init; } = [];
    public required ResponseKind ResponseKind { get; init; }

    /// <summary>
    /// The C# type of a JSON answer, otherwise <see langword="null"/>.
    /// </summary>
    public string? ResponseTypeName { get; init; }

    /// <summary>
    /// Whether the description asks for one page of a list.
    /// </summary>
    public bool IsPage { get; init; }
}
