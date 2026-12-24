namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// The kind of the body of an operation. The names are the members of <c language="text">AzuraCastBodyKind</c> in the library.
/// </summary>
internal enum BodyKind
{
    None,
    Json,
    Multipart
}
