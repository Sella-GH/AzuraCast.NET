using System;
using System.Collections.Generic;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A matrix whose one row expects the wrong exception.
/// </summary>
internal sealed class WrongExpectationMatrix : EnsureSuccessStatusCodeErrorMatrixTests
{
    private protected override IReadOnlyList<ErrorMatrixRow> Rows { get; } =
    [
        new("wrong type", 404, contentType: null, body: null, typeof(InvalidOperationException))
    ];
}
