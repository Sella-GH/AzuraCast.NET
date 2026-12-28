namespace CodeRules.GuideBlocks.Tests;

internal static class TestPlaceholders
{
    public const string Source = """
        #nullable enable
        global using static global::DocumentationPlaceholders;

        internal static class DocumentationPlaceholders
        {
            public static global::CodeRules.GuideBlocks.GuideFiles client => default!;

            public static global::System.Threading.CancellationToken cancellationToken => default;
        }
        """;
}
