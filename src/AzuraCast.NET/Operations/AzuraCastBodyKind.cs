namespace AzuraCast.Api.Operations;

/// <summary>
/// The kind of the body that an operation sends.
/// </summary>
internal enum AzuraCastBodyKind
{
    /// <summary>
    /// The operation sends no body.
    /// </summary>
    None,

    /// <summary>
    /// The operation sends a JSON body, described by a <see cref="System.Text.Json.Serialization.Metadata.JsonTypeInfo"/>.
    /// </summary>
    Json,

    /// <summary>
    /// The operation sends a <c language="text">multipart/form-data</c> body whose parts the description lists.
    /// </summary>
    Multipart
}
