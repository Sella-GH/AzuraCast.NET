// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Settings;

/// <summary>
/// The <c language="text">Settings</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastSettings
{
    /// <summary>
    /// The <c language="text">app_unique_identifier</c> property of the AzuraCast API.
    /// </summary>
    public string AppUniqueIdentifier
    {
        get;
        init => field = value ?? string.Empty;
    } = string.Empty;

    /// <summary>
    /// Site Base URL.
    /// </summary>
    /// <example>https://example.com</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? BaseUrl { get; init; }

    /// <summary>
    /// AzuraCast Instance Name.
    /// </summary>
    /// <example>My AzuraCast Instance</example>
    public string? InstanceName { get; init; }

    /// <summary>
    /// Prefer Browser URL (If Available).
    /// </summary>
    /// <example>false</example>
    public bool PreferBrowserUrl { get; init; }

    /// <summary>
    /// Use Web Proxy for Radio.
    /// </summary>
    /// <example>false</example>
    public bool UseRadioProxy { get; init; }

    /// <summary>
    /// Days of Playback History to Keep.
    /// </summary>
    public long HistoryKeepDays { get; init; }

    /// <summary>
    /// Always Use HTTPS.
    /// </summary>
    /// <example>false</example>
    public bool AlwaysUseSsl { get; init; }

    /// <summary>
    /// API 'Access-Control-Allow-Origin' header.
    /// </summary>
    /// <example>*</example>
    public string? ApiAccessControl { get; init; }

    /// <summary>
    /// Allow stations to manually edit Liquidsoap code.
    /// </summary>
    /// <example>true</example>
    public bool EnableLiquidsoapEditing { get; init; }

    /// <summary>
    /// Allow stations to dispatch webhooks.
    /// </summary>
    /// <example>true</example>
    public bool EnableAllWebhooks { get; init; }

    /// <summary>
    /// Prevent users from using local IPs or URLs in Webhooks, etc.
    /// </summary>
    /// <example>true</example>
    public bool FilterLocalUserUrls { get; init; }

    /// <summary>
    /// Whether to use high-performance static JSON for Now Playing data updates.
    /// </summary>
    /// <example>false</example>
    public bool EnableStaticNowplaying { get; init; }

    /// <summary>
    /// Listener Analytics Collection.
    /// </summary>
    public AzuraCastAnalyticsLevel? Analytics { get; init; }

    /// <summary>
    /// Check for Updates and Announcements.
    /// </summary>
    /// <example>true</example>
    public bool CheckForUpdates { get; init; }

    /// <summary>
    /// Results of the latest update check.
    /// </summary>
    public AzuraCastAdminUpdateDetails? UpdateResults { get; init; }

    /// <summary>
    /// The UNIX timestamp when updates were last checked.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset UpdateLastRun { get; init; }

    /// <summary>
    /// Base Theme for Public Pages.
    /// </summary>
    /// <example>light</example>
    public AzuraCastSupportedTheme? PublicTheme { get; init; }

    /// <summary>
    /// Hide Album Art on Public Pages.
    /// </summary>
    /// <example>false</example>
    public bool HideAlbumArt { get; init; }

    /// <summary>
    /// Homepage Redirect URL.
    /// </summary>
    /// <example>https://example.com/</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? HomepageRedirectUrl { get; init; }

    /// <summary>
    /// Default Album Art URL.
    /// </summary>
    /// <example>https://example.com/image.jpg</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? DefaultAlbumArtUrl { get; init; }

    /// <summary>
    /// Attempt to fetch album art from external sources when processing media.
    /// </summary>
    /// <example>false</example>
    public bool UseExternalAlbumArtWhenProcessingMedia { get; init; }

    /// <summary>
    /// Attempt to fetch album art from external sources in API requests.
    /// </summary>
    /// <example>false</example>
    public bool UseExternalAlbumArtInApis { get; init; }

    /// <summary>
    /// An API key to connect to Last.fm services, if provided.
    /// </summary>
    /// <example>SAMPLE-API-KEY</example>
    public string? LastFmApiKey { get; init; }

    /// <summary>
    /// Hide AzuraCast Branding on Public Pages.
    /// </summary>
    /// <example>false</example>
    public bool HideProductName { get; init; }

    /// <summary>
    /// Custom CSS for Public Pages.
    /// </summary>
    public string? PublicCustomCss { get; init; }

    /// <summary>
    /// Custom JS for Public Pages.
    /// </summary>
    public string? PublicCustomJs { get; init; }

    /// <summary>
    /// Custom CSS for Internal Pages.
    /// </summary>
    public string? InternalCustomCss { get; init; }

    /// <summary>
    /// Whether backup is enabled.
    /// </summary>
    /// <example>false</example>
    public bool BackupEnabled { get; init; }

    /// <summary>
    /// The timecode (i.e. 400 for 4:00AM) when automated backups should run.
    /// </summary>
    /// <example>400</example>
    public string? BackupTimeCode { get; init; }

    /// <summary>
    /// Whether to exclude media in automated backups.
    /// </summary>
    /// <example>false</example>
    public bool BackupExcludeMedia { get; init; }

    /// <summary>
    /// Number of backups to keep, or infinite if zero/null.
    /// </summary>
    /// <example>2</example>
    public long BackupKeepCopies { get; init; }

    /// <summary>
    /// The storage location ID for automated backups.
    /// </summary>
    /// <example>1</example>
    public long? BackupStorageLocation { get; init; }

    /// <summary>
    /// The output format for the automated backup.
    /// </summary>
    /// <example>zip</example>
    public string? BackupFormat { get; init; }

    /// <summary>
    /// The UNIX timestamp when automated backup was last run.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset BackupLastRun { get; init; }

    /// <summary>
    /// The output of the latest automated backup task.
    /// </summary>
    public string? BackupLastOutput { get; init; }

    /// <summary>
    /// The UNIX timestamp when setup was last completed.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset SetupCompleteTime { get; init; }

    /// <summary>
    /// Temporarily disable all sync tasks.
    /// </summary>
    /// <example>false</example>
    public bool SyncDisabled { get; init; }

    /// <summary>
    /// The last run timestamp for the unified sync task.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset SyncLastRun { get; init; }

    /// <summary>
    /// This installation's external IP.
    /// </summary>
    /// <example>192.168.1.1</example>
    public string? ExternalIp { get; init; }

    /// <summary>
    /// The license key for the Maxmind Geolite download.
    /// </summary>
    public string? GeoliteLicenseKey { get; init; }

    /// <summary>
    /// The UNIX timestamp when the Maxmind Geolite was last downloaded.
    /// </summary>
    /// <example>1609480800</example>
    [JsonConverter(typeof(AzuraCastUnixSecondsConverter))]
    public DateTimeOffset GeoliteLastRun { get; init; }

    /// <summary>
    /// Enable e-mail delivery across the application.
    /// </summary>
    /// <example>true</example>
    public bool MailEnabled { get; init; }

    /// <summary>
    /// The name of the sender of system e-mails.
    /// </summary>
    /// <example>AzuraCast</example>
    public string? MailSenderName { get; init; }

    /// <summary>
    /// The e-mail address of the sender of system e-mails.
    /// </summary>
    /// <example>example@example.com</example>
    public string? MailSenderEmail { get; init; }

    /// <summary>
    /// The host to send outbound SMTP mail.
    /// </summary>
    /// <example>smtp.example.com</example>
    public string? MailSmtpHost { get; init; }

    /// <summary>
    /// The port for sending outbound SMTP mail.
    /// </summary>
    /// <example>465</example>
    public long MailSmtpPort { get; init; }

    /// <summary>
    /// The username when connecting to SMTP mail.
    /// </summary>
    /// <example>username</example>
    public string? MailSmtpUsername { get; init; }

    /// <summary>
    /// The password when connecting to SMTP mail.
    /// </summary>
    /// <example>password</example>
    public string? MailSmtpPassword { get; init; }

    /// <summary>
    /// Whether to use a secure (TLS) connection when sending SMTP mail.
    /// </summary>
    /// <example>true</example>
    public bool MailSmtpSecure { get; init; }

    /// <summary>
    /// The external avatar service to use when fetching avatars.
    /// </summary>
    /// <example>libravatar</example>
    public string? AvatarService { get; init; }

    /// <summary>
    /// The default avatar URL.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? AvatarDefaultUrl { get; init; }

    /// <summary>
    /// ACME (LetsEncrypt) e-mail address.
    /// </summary>
    public string? AcmeEmail { get; init; }

    /// <summary>
    /// ACME (LetsEncrypt) domain name(s).
    /// </summary>
    public string? AcmeDomains { get; init; }

    /// <summary>
    /// IP Address Source.
    /// </summary>
    public AzuraCastIpSource? IpSource { get; init; }

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "The method has one statement for each property of the record, and the AzuraCast API sets how many there are (2026-12-25).")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"AppUniqueIdentifier = {AppUniqueIdentifier}");
        builder.Append(CultureInfo.CurrentCulture, $", BaseUrl = {BaseUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", InstanceName = {InstanceName}");
        builder.Append(CultureInfo.CurrentCulture, $", PreferBrowserUrl = {PreferBrowserUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", UseRadioProxy = {UseRadioProxy}");
        builder.Append(CultureInfo.CurrentCulture, $", HistoryKeepDays = {HistoryKeepDays}");
        builder.Append(CultureInfo.CurrentCulture, $", AlwaysUseSsl = {AlwaysUseSsl}");
        builder.Append(CultureInfo.CurrentCulture, $", ApiAccessControl = {ApiAccessControl}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableLiquidsoapEditing = {EnableLiquidsoapEditing}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableAllWebhooks = {EnableAllWebhooks}");
        builder.Append(CultureInfo.CurrentCulture, $", FilterLocalUserUrls = {FilterLocalUserUrls}");
        builder.Append(CultureInfo.CurrentCulture, $", EnableStaticNowplaying = {EnableStaticNowplaying}");
        builder.Append(CultureInfo.CurrentCulture, $", Analytics = {Analytics}");
        builder.Append(CultureInfo.CurrentCulture, $", CheckForUpdates = {CheckForUpdates}");
        builder.Append(CultureInfo.CurrentCulture, $", UpdateResults = {UpdateResults}");
        builder.Append(CultureInfo.CurrentCulture, $", UpdateLastRun = {UpdateLastRun}");
        builder.Append(CultureInfo.CurrentCulture, $", PublicTheme = {PublicTheme}");
        builder.Append(CultureInfo.CurrentCulture, $", HideAlbumArt = {HideAlbumArt}");
        builder.Append(CultureInfo.CurrentCulture, $", HomepageRedirectUrl = {HomepageRedirectUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", DefaultAlbumArtUrl = {DefaultAlbumArtUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", UseExternalAlbumArtWhenProcessingMedia = {UseExternalAlbumArtWhenProcessingMedia}");
        builder.Append(CultureInfo.CurrentCulture, $", UseExternalAlbumArtInApis = {UseExternalAlbumArtInApis}");
        builder.Append(CultureInfo.CurrentCulture, $", HideProductName = {HideProductName}");
        builder.Append(CultureInfo.CurrentCulture, $", PublicCustomCss = {PublicCustomCss}");
        builder.Append(CultureInfo.CurrentCulture, $", PublicCustomJs = {PublicCustomJs}");
        builder.Append(CultureInfo.CurrentCulture, $", InternalCustomCss = {InternalCustomCss}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupEnabled = {BackupEnabled}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupTimeCode = {BackupTimeCode}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupExcludeMedia = {BackupExcludeMedia}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupKeepCopies = {BackupKeepCopies}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupStorageLocation = {BackupStorageLocation}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupFormat = {BackupFormat}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupLastRun = {BackupLastRun}");
        builder.Append(CultureInfo.CurrentCulture, $", BackupLastOutput = {BackupLastOutput}");
        builder.Append(CultureInfo.CurrentCulture, $", SetupCompleteTime = {SetupCompleteTime}");
        builder.Append(CultureInfo.CurrentCulture, $", SyncDisabled = {SyncDisabled}");
        builder.Append(CultureInfo.CurrentCulture, $", SyncLastRun = {SyncLastRun}");
        builder.Append(CultureInfo.CurrentCulture, $", ExternalIp = {ExternalIp}");
        builder.Append(CultureInfo.CurrentCulture, $", GeoliteLastRun = {GeoliteLastRun}");
        builder.Append(CultureInfo.CurrentCulture, $", MailEnabled = {MailEnabled}");
        builder.Append(CultureInfo.CurrentCulture, $", MailSenderName = {MailSenderName}");
        builder.Append(CultureInfo.CurrentCulture, $", MailSenderEmail = {MailSenderEmail}");
        builder.Append(CultureInfo.CurrentCulture, $", MailSmtpHost = {MailSmtpHost}");
        builder.Append(CultureInfo.CurrentCulture, $", MailSmtpPort = {MailSmtpPort}");
        builder.Append(CultureInfo.CurrentCulture, $", MailSmtpUsername = {MailSmtpUsername}");
        builder.Append(CultureInfo.CurrentCulture, $", MailSmtpSecure = {MailSmtpSecure}");
        builder.Append(CultureInfo.CurrentCulture, $", AvatarService = {AvatarService}");
        builder.Append(CultureInfo.CurrentCulture, $", AvatarDefaultUrl = {AvatarDefaultUrl}");
        builder.Append(CultureInfo.CurrentCulture, $", AcmeEmail = {AcmeEmail}");
        builder.Append(CultureInfo.CurrentCulture, $", AcmeDomains = {AcmeDomains}");
        builder.Append(CultureInfo.CurrentCulture, $", IpSource = {IpSource}");
        return true;
    }
}
