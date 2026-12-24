using System;

namespace AzuraCast.Api.Operations;

/// <summary>
/// Marks a client method as the implementation of one operation of the AzuraCast OpenAPI document.
/// </summary>
/// <param name="operationId">The operationId of the operation in the document.</param>
/// <remarks>
/// The contract tests read the marks to list the operations that still have no method.
/// An operation whose list the server pages has two methods, one for the whole list and one for a page of it.
/// </remarks>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class AzuraCastOperationAttribute(string operationId) : Attribute
{
    /// <summary>
    /// Gets the operationId of the operation in the document.
    /// </summary>
    public string OperationId { get; } = operationId;

    /// <summary>
    /// Gets whether the method reads one page of the list instead of the whole list.
    /// </summary>
    public bool IsPage { get; init; }
}
