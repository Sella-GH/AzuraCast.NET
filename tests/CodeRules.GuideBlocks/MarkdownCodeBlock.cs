using System.Globalization;

namespace CodeRules.GuideBlocks;

/// <summary>
/// A C# code block of a Markdown file that the tests compile, or the finding that stops it from being one.
/// </summary>
public sealed record class MarkdownCodeBlock
{
    /// <summary>
    /// Gets the repository path of the Markdown file, with forward slashes.
    /// </summary>
    public required string Path { get; init; }

    /// <summary>
    /// Gets the line of the file where the code of the block starts, counted from 1.
    /// </summary>
    public required int Line { get; init; }

    /// <summary>
    /// Gets the code, without the indentation of the fence.
    /// </summary>
    public required string Text { get; init; }

    /// <summary>
    /// Gets the finding in the form of a compiler message, or <see langword="null"/> when the block is fine.
    /// </summary>
    public string? Problem { get; init; }

    /// <summary>
    /// Gets the id of the framework tab that holds the block, such as <c language="text">net11</c>, or <see langword="null"/> for a block of every framework.
    /// </summary>
    public string? Framework { get; init; }

    /// <summary>
    /// Gets the path and the line, which name the block in a test run.
    /// </summary>
    public string Name
        => string.Create(CultureInfo.InvariantCulture, $"{Path}:{Line}");
}
