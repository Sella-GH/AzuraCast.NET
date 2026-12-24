using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Operations;

/// <summary>
/// The body or the answer type of an operation that sends no body or returns nothing the library reads.
/// </summary>
[SuppressMessage("Major Code Smell", "S2094:Classes should not be empty", Justification = "A marker type that names the absence of a body or an answer as a type argument of a request description (2026-12-11).")]
internal sealed class AzuraCastNoContent;
