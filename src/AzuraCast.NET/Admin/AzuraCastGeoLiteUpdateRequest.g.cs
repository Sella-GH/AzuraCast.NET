// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Text;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin;

/// <summary>
/// The body of the request <c language="text">postGeoLite</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastGeoLiteUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// The <c language="text">key</c> property of the AzuraCast API.
    /// </summary>
    public string? Key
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
            "key" => _setProperties.IsMarked(0),
            _ => true
        };

    [SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "The compiler calls it on the record with a builder, and a record with nothing but secrets writes nothing (2026-12-25).")]
    [SuppressMessage("Design", "MA0038:Make method static", Justification = "The compiler calls it on the record with a builder, and a record with nothing but secrets writes nothing (2026-12-25).")]
    [SuppressMessage("Style", "IDE0060:Remove unused parameter", Justification = "The compiler calls it on the record with a builder, and a record with nothing but secrets writes nothing (2026-12-25).")]
    private bool PrintMembers(StringBuilder builder)
        => false;
}
