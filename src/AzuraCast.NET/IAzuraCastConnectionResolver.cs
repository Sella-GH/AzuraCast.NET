using System.Threading;
using System.Threading.Tasks;

namespace AzuraCast.Api;

/// <summary>
/// Supplies the connection of each call, so a consumer keeps its servers and keys where it already keeps them, such as in a database.
/// </summary>
/// <remarks>
/// The client asks once per call, before it builds the request, so the retries of that call use the same answer and the next call sees a changed one.
/// Calls that run at the same time ask at the same time, so a resolver has to allow several threads at once.
/// A watch of the live feed asks once for each station it reads and again for each connection of the feed.
/// An exception of the resolver reaches the caller as an <see cref="Errors.AzuraCastConnectionException"/> that holds it, except an <see cref="Errors.AzuraCastException"/> and a cancellation of the caller, which pass through.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html">Connect to an AzuraCast installation</seealso>
public interface IAzuraCastConnectionResolver
{
    /// <summary>
    /// Supplies the connection of one call.
    /// </summary>
    /// <param name="context">What the call is about.</param>
    /// <param name="cancellationToken">A token to cancel the call.</param>
    /// <returns>The connection to call.</returns>
    public ValueTask<AzuraCastConnection> ResolveAsync(AzuraCastCallContext context, CancellationToken cancellationToken = default);
}
