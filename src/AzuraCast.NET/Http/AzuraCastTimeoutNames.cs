namespace AzuraCast.Api.Http;

/// <summary>
/// The names of the timeouts of the library, which the log event <c language="text">TimeoutElapsed</c> carries.
/// </summary>
internal static class AzuraCastTimeoutNames
{
    /// <summary>
    /// The timeout of one attempt of the standard pipeline.
    /// </summary>
    internal const string Attempt = "attempt timeout";

    /// <summary>
    /// The timeout of a whole request of the standard pipeline, its retries included.
    /// </summary>
    internal const string TotalRequest = "total request timeout";

    /// <summary>
    /// The timeout of a transfer, in its pipeline or in the sender.
    /// </summary>
    internal const string Transfer = "transfer timeout";

    /// <summary>
    /// The time a body may take to arrive after its headers.
    /// </summary>
    internal const string Body = "body timeout";

    /// <summary>
    /// The time the headers of the event stream may take to arrive.
    /// </summary>
    internal const string Connect = "connect timeout";
}
