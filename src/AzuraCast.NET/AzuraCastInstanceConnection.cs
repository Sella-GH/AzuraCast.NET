namespace AzuraCast.Api;

/// <summary>
/// The connection of an instance together with the options that it was built from, so a change of the options is noticed.
/// </summary>
/// <param name="options">The options of the instance.</param>
/// <param name="connection">The connection that was built from the options.</param>
internal sealed class AzuraCastInstanceConnection(AzuraCastClientOptions options, AzuraCastConnection connection)
{
    public AzuraCastClientOptions Options { get; } = options;
    public AzuraCastConnection Connection { get; } = connection;
}
