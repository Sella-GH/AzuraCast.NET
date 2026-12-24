using System;

using AzuraCast.Api.Errors;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// The three standard constructors of one exception.
/// </summary>
internal sealed class ErrorsStandardConstructors(string name, Func<AzuraCastException> empty, Func<string, AzuraCastException> withMessage, Func<string, Exception?, AzuraCastException> withInner)
{
    public string Name { get; } = name;
    public Func<AzuraCastException> Empty { get; } = empty;
    public Func<string, AzuraCastException> WithMessage { get; } = withMessage;
    public Func<string, Exception?, AzuraCastException> WithInner { get; } = withInner;
}
