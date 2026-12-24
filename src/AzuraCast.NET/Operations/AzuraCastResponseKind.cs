namespace AzuraCast.Api.Operations;

/// <summary>
/// The kind of the answer that an operation returns on success.
/// </summary>
internal enum AzuraCastResponseKind
{
    /// <summary>
    /// The operation returns nothing that the library reads.
    /// </summary>
    None,

    /// <summary>
    /// The operation returns the status object of the API (<c language="text">Api_Status</c>).
    /// </summary>
    Status,

    /// <summary>
    /// The operation returns JSON data, described by a <see cref="System.Text.Json.Serialization.Metadata.JsonTypeInfo"/>.
    /// </summary>
    Json,

    /// <summary>
    /// The operation returns text, such as a CSV file or the Prometheus measurements.
    /// </summary>
    Text,

    /// <summary>
    /// The operation returns a binary download or an image.
    /// </summary>
    Binary
}
