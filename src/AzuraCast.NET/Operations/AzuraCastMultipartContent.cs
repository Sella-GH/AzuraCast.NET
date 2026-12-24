using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Operations;

/// <summary>
/// The body type of an operation that sends a <c language="text">multipart/form-data</c> body.
/// </summary>
/// <remarks>
/// The parts are in the description.
/// </remarks>
[SuppressMessage("Major Code Smell", "S2094:Classes should not be empty", Justification = "A marker type that names a multipart body as a type argument of a request description (2026-12-11).")]
internal sealed class AzuraCastMultipartContent;
