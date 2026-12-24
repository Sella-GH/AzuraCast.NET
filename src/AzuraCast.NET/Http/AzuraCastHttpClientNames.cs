using System;

namespace AzuraCast.Api.Http;

/// <summary>
/// The fixed names of the named clients of <see cref="System.Net.Http.IHttpClientFactory"/>, never built from a URL, so the factory keeps one handler per name.
/// </summary>
/// <remarks>
/// The names start with the namespace of the library, so they cannot collide with a client of the consumer.
/// </remarks>
internal static class AzuraCastHttpClientNames
{
    /// <summary>
    /// The name of the one client for connections made at run time, which has no base address.
    /// </summary>
    internal const string Shared = "AzuraCast.Api.Http";
    private const string InstancePrefix = "AzuraCast.Api.Http.Instance:";
    private const string TransferSuffix = ":transfer";

    /// <summary>
    /// Gets the name of the client of one configured instance.
    /// </summary>
    /// <param name="instanceName">The name of the instance, without a colon.</param>
    /// <returns>The client name.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="instanceName"/> is <see langword="null"/>.</exception>
    /// <exception cref="System.ArgumentException"><paramref name="instanceName"/> is empty, white space or contains a colon.</exception>
    public static string ForInstance(string instanceName)
    {
        AzuraCastInstanceName.ThrowIfInvalid(instanceName);

        return InstancePrefix + instanceName;
    }

    /// <summary>
    /// Gets the name of the transfer client that belongs to a client, which serves uploads and downloads.
    /// </summary>
    /// <param name="clientName">The name of the client for ordinary calls.</param>
    /// <returns>The transfer client name.</returns>
    public static string ForTransfer(string clientName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(clientName);

        return clientName + TransferSuffix;
    }

    /// <summary>
    /// Tells whether a client name is one of the library's, a client for ordinary calls or its transfer client.
    /// </summary>
    /// <param name="clientName">The name the factory builds a handler for.</param>
    /// <returns><see langword="true"/> for the shared client, a client of an instance and the transfer client of either.</returns>
    public static bool IsLibraryClient(string clientName)
    {
        ArgumentNullException.ThrowIfNull(clientName);

        string name = (clientName.EndsWith(TransferSuffix, StringComparison.Ordinal))
            ? clientName[..^TransferSuffix.Length]
            : clientName;

        return string.Equals(name, Shared, StringComparison.Ordinal) || name.StartsWith(InstancePrefix, StringComparison.Ordinal);
    }
}
