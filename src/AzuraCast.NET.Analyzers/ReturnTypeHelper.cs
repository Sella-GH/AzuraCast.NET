using System;

using Microsoft.CodeAnalysis;

namespace AzuraCast.NET.Analyzers;

/// <summary>
/// Looks through the wrappers of a returned type.
/// </summary>
internal static class ReturnTypeHelper
{
    private const string TaskName = "System.Threading.Tasks.Task<TResult>";
    private const string ValueTaskName = "System.Threading.Tasks.ValueTask<TResult>";

    /// <summary>
    /// Returns the result type of a <c language="csharp">Task&lt;T&gt;</c> or <c language="csharp">ValueTask&lt;T&gt;</c>, and the type itself for every other type.
    /// </summary>
    /// <param name="type">The returned type.</param>
    /// <returns>The type that the caller works with.</returns>
    internal static ITypeSymbol Unwrap(ITypeSymbol type)
        => (type is INamedTypeSymbol { IsGenericType: true, TypeArguments.Length: 1 } named && IsTask(named))
            ? named.TypeArguments[0]
            : type;

    private static bool IsTask(INamedTypeSymbol type)
    {
        string name = type.OriginalDefinition.ToDisplayString();

        return string.Equals(name, TaskName, StringComparison.Ordinal) || string.Equals(name, ValueTaskName, StringComparison.Ordinal);
    }
}
