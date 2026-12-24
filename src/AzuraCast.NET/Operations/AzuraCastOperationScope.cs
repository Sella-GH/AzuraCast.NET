namespace AzuraCast.Api.Operations;

/// <summary>
/// Who may call an operation, as the tag of the operation in the OpenAPI document says.
/// </summary>
public enum AzuraCastOperationScope
{
    /// <summary>
    /// An endpoint of the public API (<c language="text">Public: *</c>).
    /// </summary>
    Public,

    /// <summary>
    /// An endpoint of the account of the user of the API key (<c language="text">My Account</c>, and the dashboard).
    /// </summary>
    Account,

    /// <summary>
    /// An endpoint of the administration (<c language="text">Administration: *</c>).
    /// </summary>
    Admin,

    /// <summary>
    /// An endpoint of one station (<c language="text">Stations: *</c>).
    /// </summary>
    /// <remarks>
    /// The path has a <c language="text">station_id</c> parameter.
    /// </remarks>
    Station
}
