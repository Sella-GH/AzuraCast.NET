using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

using AzuraCast.Api.Http;

namespace AzuraCast.Api;

/// <summary>
/// The options of one instance registered by name: where it is, its key, how long a call may take and how large a chunk of an upload is.
/// </summary>
/// <remarks>
/// A value that depends on the property alone is checked when it is assigned: the setter throws an exception that names the property, also inside the delegate of <see cref="AzuraCastServiceCollectionExtensions.AddAzuraCast(Microsoft.Extensions.DependencyInjection.IServiceCollection, string, System.Action{AzuraCastClientOptions}, System.Action{Microsoft.Extensions.DependencyInjection.IHttpClientBuilder}?)"/>.
/// A value from configuration fails as an <see cref="Microsoft.Extensions.Options.OptionsValidationException"/> that names the instance, the option and the path.
/// What needs several properties is checked when the host starts, so a failure there names the instance and the option: the address is set, an <c language="text">http://</c> address comes with <see cref="AllowInsecureHttp"/>, and <see cref="TotalRequestTimeout"/> is not shorter than <see cref="AttemptTimeout"/>.
/// A change that the options monitor reports applies to the next call.
/// A reloaded configuration section reports its change.
/// Options set in code need a change token source of the host for the name of the instance.
/// The HTTP pipelines of the instance are built again at the next call, so the timeouts of a pipeline apply to the first call after the change.
/// Options that fail the check after a change fail the next call with an <see cref="Errors.AzuraCastConnectionException"/>, and the reload of a configuration section that brought the change does not throw.
/// </remarks>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/connect-to-an-installation.html">Connect to an AzuraCast installation</seealso>
/// <seealso href="https://azuracast-dotnet.github.sellara.dev/guides/log-the-calls.html">Log the calls</seealso>
public sealed class AzuraCastClientOptions
{
    internal static readonly TimeSpan MinTime = TimeSpan.FromSeconds(1);
    internal static readonly TimeSpan MaxCallTime = TimeSpan.FromHours(1);
    internal static readonly TimeSpan MaxTransferTime = TimeSpan.FromDays(1);
    internal const int MinUploadChunkSize = 64 * 1024;
    internal const int MaxUploadChunkSize = 100 * 1024 * 1024;

    /// <summary>
    /// Gets or sets the address of the installation, such as <c language="text">https://radio.example/</c>, or <see langword="null"/> while it is not set.
    /// </summary>
    /// <exception cref="System.ArgumentException">The value is not an absolute <c language="text">http://</c> or <c language="text">https://</c> address without user information, query, fragment or IPv6 zone ID.</exception>
    /// <remarks>
    /// The address must be set before the options are used, and an <c language="text">http://</c> address needs <see cref="AllowInsecureHttp"/>. The check of the options reports both.
    /// </remarks>
    [Required]
    public Uri? BaseAddress
    {
        get;
        set
        {
            if (value is not null)
                AzuraCastConnection.ThrowIfInvalidAddress(value, nameof(BaseAddress));

            field = value;
        }
    }

    /// <summary>
    /// Gets or sets the API key, or <see langword="null"/> to call without one.
    /// </summary>
    /// <exception cref="System.ArgumentException">The value is empty, white space or holds a character that a header cannot carry.</exception>
    public string? ApiKey
    {
        get;
        set
        {
            if (value is not null)
                AzuraCastConnection.ThrowIfInvalidKey(value, nameof(ApiKey));

            field = value;
        }
    }

    /// <summary>
    /// Gets or sets a value that tells whether an <c language="text">http://</c> address is allowed, which sends the key in clear text.
    /// </summary>
    /// <remarks>Defaults to <see langword="false"/>.</remarks>
    public bool AllowInsecureHttp { get; set; }

    /// <summary>
    /// Gets or sets a value that tells whether the <c language="text">Trace</c> records of the category <c language="text">AzuraCast.Api</c> carry the raw data: the API key, the host, the query, every header and the bodies, unredacted.
    /// </summary>
    /// <remarks>
    /// Defaults to <see langword="false"/>, which masks the key, removes the host and writes a body as its content type and length.
    /// The switch is for development, never for production logs or bug reports: with it on, anyone who reads the <c language="text">Trace</c> output reads the key.
    /// The library logs a warning the first time a client of the instance reads the switch as on.
    /// <c language="text">Debug</c> and the levels above it never carry that data, whatever the switch says.
    /// A change applies to the next call, and a client of a connection or a resolver takes the switch of <see cref="AzuraCastSharedClientOptions.LogSensitiveData"/> instead.
    /// </remarks>
    public bool LogSensitiveData { get; set; }

    /// <summary>
    /// Gets or sets the time one attempt of a call may take until the headers of the answer arrive, from one second to one hour.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>Defaults to 10 seconds.</remarks>
    public TimeSpan AttemptTimeout
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinTime, nameof(AttemptTimeout));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxCallTime, nameof(AttemptTimeout));
            field = value;
        }
    } = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Gets or sets the time all attempts of a call may take together until the headers of the answer arrive, from one second to one hour and not shorter than <see cref="AttemptTimeout"/>.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>
    /// Defaults to 30 seconds.
    /// The order of the two timeouts is part of the check of the options, because it needs both values.
    /// </remarks>
    public TimeSpan TotalRequestTimeout
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinTime, nameof(TotalRequestTimeout));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxCallTime, nameof(TotalRequestTimeout));
            field = value;
        }
    } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Gets or sets the time the body of an answer may take to arrive after its headers, from one second to one hour.
    /// </summary>
    /// <exception cref="System.ArgumentOutOfRangeException">The value is outside its range.</exception>
    /// <remarks>Defaults to 30 seconds.</remarks>
    public TimeSpan BodyTimeout
    {
        get;
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinTime, nameof(BodyTimeout));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxCallTime, nameof(BodyTimeout));
            field = value;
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
        [SuppressMessage("Usage", "MA0015:Specify the parameter name in ArgumentException", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        [SuppressMessage("Major Code Smell", "S3236:Caller information arguments should not be provided explicitly", Justification = "A setter passes its property name, because the argument expression would only say value (2026-12-18).")]
        set
        {
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinTime, nameof(TransferTimeout));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxTransferTime, nameof(TransferTimeout));
            field = value;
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
            ArgumentOutOfRangeException.ThrowIfLessThan(value, MinUploadChunkSize, nameof(UploadChunkSize));
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, MaxUploadChunkSize, nameof(UploadChunkSize));
            field = value;
        }
    } = AzuraCastHttpSender.DefaultUploadChunkSize;

    /// <summary>
    /// Builds the connection that these options describe.
    /// </summary>
    /// <returns>The connection.</returns>
    /// <exception cref="System.InvalidOperationException">The base address is not set.</exception>
    /// <exception cref="System.ArgumentException">The base address or the key is one that <see cref="AzuraCastConnection"/> rejects.</exception>
    internal AzuraCastConnection ToConnection()
        => new(BaseAddress ?? throw new InvalidOperationException("The base address is not set."), ApiKey, AllowInsecureHttp);
}
