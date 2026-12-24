using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace AzuraCast.Api.Errors;

/// <summary>
/// Converts an HTTP status to its number.
/// </summary>
internal static class AzuraCastStatusCodes
{
    /// <summary>
    /// Gets the number of a status, such as 404.
    /// </summary>
    /// <param name="statusCode">The HTTP status.</param>
    /// <returns>The number.</returns>
    [SuppressMessage("Style", "MA0181:Do not use cast", Justification = "The enum's underlying value is the status number, and a log parameter takes the number (2026-12-13).")]
    public static int ToNumber(HttpStatusCode statusCode)
        => (int)statusCode;
}
