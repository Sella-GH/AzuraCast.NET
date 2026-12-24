using System;
using System.Diagnostics.CodeAnalysis;

using AzuraCast.Api.Http;

namespace AzuraCast.Api;

/// <summary>
/// The options of the clients that a factory makes from a connection or a resolver: how long a body and a transfer may take, how large a chunk of an upload is, and whether the <c language="text">Trace</c> records carry the raw data.
/// </summary>
/// <remarks>
/// Set them for every such client of a host with <see cref="AzuraCastServiceCollectionExtensions.AddAzuraCastClientFactory(Microsoft.Extensions.DependencyInjection.IServiceCollection, System.Action{AzuraCastSharedClientOptions}, System.Action{Microsoft.Extensions.DependencyInjection.IHttpClientBuilder}?)"/> or from a configuration section, and for one client with an overload of <see cref="IAzuraCastClientFactory.Create(AzuraCastConnection, AzuraCastSharedClientOptions)"/> or <see cref="AzuraCastClient"/>.
/// The options of one client override the options of the host property by property: a property that they set wins, and every other property keeps the value of the host.
/// A value is checked when it is assigned: the setter throws an exception that names the property.
/// The factory copies the options of one client when it makes the client, so a later change of that object does not reach it.
/// The options of the host are read again for each call, so a reloaded section applies to the next call of every client.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html">Connect to an AzuraCast installation</seealso>
public sealed class AzuraCastSharedClientOptions
{
    /// <summary>
    /// Gets or sets a value that tells whether the <c language="text">Trace</c> records of the category <c language="text">AzuraCast.Api</c> carry the raw data: the API key, the host, the query, every header and the bodies, unredacted.
    /// </summary>
    /// <remarks>
    /// Defaults to <see langword="false"/>, with the same meaning as <see cref="AzuraCastClientOptions.LogSensitiveData"/>.
    /// The library logs a warning the first time a client of the factory reads the switch as on.
    /// The static <see cref="AzuraCastClient"/> logs nothing, so the switch has no effect there.
    /// </remarks>
    public bool LogSensitiveData
    {
        get;
        set
        {
            field = value;
            IsLogSensitiveDataSet = true;
        }
    }

    /// <summary>
    /// Gets or sets the time the body of an answer may take to arrive after its headers, from one second to one hour.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>Defaults to 30 seconds.</remarks>
    public TimeSpan BodyTimeout
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-21).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-21).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, AzuraCastClientOptions.MinTime, nameof(BodyTimeout));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, AzuraCastClientOptions.MaxCallTime, nameof(BodyTimeout));
            field = value;
            IsBodyTimeoutSet = true;
        }
    } = AzuraCastHttpSender.DefaultBodyTimeout;

    /// <summary>
    /// Gets or sets the time one upload or download may take until its headers arrive, retries included, from one second to one day.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>
    /// Defaults to 30 minutes.
    /// A download that follows redirects has this time for the whole chain, not for each request of it.
    /// An upload that goes in chunks has this time for all of its requests together.
    /// </remarks>
    public TimeSpan TransferTimeout
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-21).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-21).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, AzuraCastClientOptions.MinTime, nameof(TransferTimeout));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, AzuraCastClientOptions.MaxTransferTime, nameof(TransferTimeout));
            field = value;
            IsTransferTimeoutSet = true;
        }
    } = AzuraCastHttpClientRegistration.DefaultTransferTimeout;

    /// <summary>
    /// Gets or sets the most bytes of a file that one request of an upload carries, from 65536 (64 KiB) to 104857600 (100 MiB).
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>
    /// Defaults to 10 MiB (10485760).
    /// A file larger than the size goes to the server in several requests, for every upload except the two imports of a playlist, which always go in one.
    /// The library holds one chunk in memory for each running upload of a file that is larger than the size or whose length is unknown.
    /// Keep the size below the largest request that the server and a proxy in front of it accept.
    /// </remarks>
    public int UploadChunkSize
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-22).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-22).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, AzuraCastClientOptions.MinUploadChunkSize, nameof(UploadChunkSize));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, AzuraCastClientOptions.MaxUploadChunkSize, nameof(UploadChunkSize));
            field = value;
            IsUploadChunkSizeSet = true;
        }
    } = AzuraCastHttpSender.DefaultUploadChunkSize;

    /// <summary>
    /// Gets a value that tells whether <see cref="LogSensitiveData"/> was assigned, so that it overrides the value of the host.
    /// </summary>
    internal bool IsLogSensitiveDataSet { get; private set; }

    /// <summary>
    /// Gets a value that tells whether <see cref="BodyTimeout"/> was assigned, so that it overrides the value of the host.
    /// </summary>
    internal bool IsBodyTimeoutSet { get; private set; }

    /// <summary>
    /// Gets a value that tells whether <see cref="TransferTimeout"/> was assigned, so that it overrides the value of the host.
    /// </summary>
    internal bool IsTransferTimeoutSet { get; private set; }

    /// <summary>
    /// Gets a value that tells whether <see cref="UploadChunkSize"/> was assigned, so that it overrides the value of the host.
    /// </summary>
    internal bool IsUploadChunkSizeSet { get; private set; }

    /// <summary>
    /// Gets a value that tells whether every property was assigned, so that the options of the host play no part.
    /// </summary>
    internal bool IsComplete
        => IsLogSensitiveDataSet && IsBodyTimeoutSet && IsTransferTimeoutSet && IsUploadChunkSizeSet;

    /// <summary>
    /// Copies the options with what was assigned, so that a client keeps the values it was made with.
    /// </summary>
    /// <returns>The copy.</returns>
    internal AzuraCastSharedClientOptions Copy()
    {
        AzuraCastSharedClientOptions copy = new();
        if (IsLogSensitiveDataSet)
            copy.LogSensitiveData = LogSensitiveData;

        if (IsBodyTimeoutSet)
            copy.BodyTimeout = BodyTimeout;

        if (IsTransferTimeoutSet)
            copy.TransferTimeout = TransferTimeout;

        if (IsUploadChunkSizeSet)
            copy.UploadChunkSize = UploadChunkSize;

        return copy;
    }
}
