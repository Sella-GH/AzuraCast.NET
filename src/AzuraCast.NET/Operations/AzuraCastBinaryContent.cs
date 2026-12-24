using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Operations;

/// <summary>
/// The answer type of an operation that returns a binary download or an image.
/// </summary>
[SuppressMessage("Major Code Smell", "S2094:Classes should not be empty", Justification = "A marker type that names a binary answer as a type argument of a request description (2026-12-11).")]
internal sealed class AzuraCastBinaryContent;
