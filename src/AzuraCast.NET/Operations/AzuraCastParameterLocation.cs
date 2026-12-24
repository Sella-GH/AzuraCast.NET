namespace AzuraCast.Api.Operations;

/// <summary>
/// Where a parameter of an operation goes in the request.
/// </summary>
internal enum AzuraCastParameterLocation
{
    /// <summary>
    /// A segment of the path template, written as <c language="text">{name}</c>.
    /// </summary>
    Path,

    /// <summary>
    /// A key of the query string.
    /// </summary>
    Query
}
