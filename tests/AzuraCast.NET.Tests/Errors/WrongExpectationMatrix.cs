using System;
using System.Collections.Generic;

namespace AzuraCast.NET.Tests.Errors;

/// <summary>
/// A matrix whose one row expects the wrong exception.
/// </summary>
internal sealed class WrongExpectationMatrix : ErrorsMapperMatrixTests
{
    private protected override IReadOnlyList<ErrorMatrixRow> Rows { get; } =
    [
        new("wrong type", 404, contentType: null, body: null, typeof(InvalidOperationException))
    ];
}
