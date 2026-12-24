using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Tests.Contract;

public sealed class ExampleTests
{
    [Fact]
    public async Task TheDocumentHas409ExamplesAsync()
    {
        List<SchemaExample> examples = SchemaExamples.Collect(await PatchedOpenApiDocument.GetDocumentAsync());

        Assert.Equal(409, examples.Count);
    }

    [Fact]
    public async Task TheJsonKindOfEveryExampleFitsTheTypeOfItsSchemaExceptTheKnownOnesAsync()
    {
        List<SchemaExample> examples = SchemaExamples.Collect(await PatchedOpenApiDocument.GetDocumentAsync());

        string[] mismatches = [.. examples.Where(static example => !example.Fits()).Select(static example => example.Location).Order(StringComparer.Ordinal)];
        string[] known = [.. KnownExampleMismatches.Locations.Order(StringComparer.Ordinal)];

        string[] unknown = [.. mismatches.Except(known, StringComparer.Ordinal)];
        string[] stale = [.. known.Except(mismatches, StringComparer.Ordinal)];
        Assert.True
        (
            unknown.Length is 0 && stale.Length is 0,
            $"Examples that do not fit their schema and are not in KnownExampleMismatches:{Environment.NewLine}{string.Join(Environment.NewLine, unknown)}{Environment.NewLine}Entries of KnownExampleMismatches that now fit:{Environment.NewLine}{string.Join(Environment.NewLine, stale)}"
        );
    }
}
