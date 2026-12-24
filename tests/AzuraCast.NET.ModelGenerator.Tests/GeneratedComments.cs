using System;
using System.Collections.Generic;
using System.Linq;

namespace AzuraCast.NET.ModelGenerator.Tests;

internal static class GeneratedComments
{
    public static IEnumerable<string> LinesOf(string content)
        => content.Split("\r\n").Select(static line => line.Trim()).Where(static line => line.StartsWith("///", StringComparison.Ordinal));
}
