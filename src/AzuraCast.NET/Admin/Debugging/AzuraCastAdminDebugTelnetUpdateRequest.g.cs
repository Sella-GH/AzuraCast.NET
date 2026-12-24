// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Debugging;

/// <summary>
/// The body of a request that updates a <c language="text">Api_Admin_Debug_TelnetCommand</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastAdminDebugTelnetUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The Telnet command to run on the station backend.
    /// </summary>
    public required string Command
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "command" => _setProperties.IsMarked(0),
            _ => true
        };
}
