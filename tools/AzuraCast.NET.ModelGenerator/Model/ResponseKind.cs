namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// The kind of the success answer of an operation. The names are the members of <c language="text">AzuraCastResponseKind</c> in the library.
/// </summary>
internal enum ResponseKind
{
    None,
    Status,
    Json,
    Text,
    Binary
}
