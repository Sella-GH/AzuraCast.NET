// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

using AzuraCast.Api.Serialization;

namespace AzuraCast.Api.Admin.Settings;

/// <summary>
/// The body of a request that updates a <c language="text">Settings</c> of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastSettingsUpdateRequest : IAzuraCastRequestBody
{
    private RequestPropertySet _setProperties;

    /// <summary>
    /// Site Base URL.
    /// </summary>
    /// <example>https://example.com</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? BaseUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(0);
        }
    }

    /// <summary>
    /// AzuraCast Instance Name.
    /// </summary>
    /// <example>My AzuraCast Instance</example>
    public string? InstanceName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(1);
        }
    }

    /// <summary>
    /// Prefer Browser URL (If Available).
    /// </summary>
    /// <example>false</example>
    public bool? PreferBrowserUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(2);
        }
    }

    /// <summary>
    /// Use Web Proxy for Radio.
    /// </summary>
    /// <example>false</example>
    public bool? UseRadioProxy
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(3);
        }
    }

    /// <summary>
    /// Days of Playback History to Keep.
    /// </summary>
    public long? HistoryKeepDays
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(4);
        }
    }

    /// <summary>
    /// Always Use HTTPS.
    /// </summary>
    /// <example>false</example>
    public bool? AlwaysUseSsl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(5);
        }
    }

    /// <summary>
    /// API 'Access-Control-Allow-Origin' header.
    /// </summary>
    /// <example>*</example>
    public string? ApiAccessControl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(6);
        }
    }

    /// <summary>
    /// Allow stations to manually edit Liquidsoap code.
    /// </summary>
    /// <example>true</example>
    public bool? EnableLiquidsoapEditing
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(7);
        }
    }

    /// <summary>
    /// Allow stations to dispatch webhooks.
    /// </summary>
    /// <example>true</example>
    public bool? EnableAllWebhooks
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(8);
        }
    }

    /// <summary>
    /// Prevent users from using local IPs or URLs in Webhooks, etc.
    /// </summary>
    /// <example>true</example>
    public bool? FilterLocalUserUrls
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(9);
        }
    }

    /// <summary>
    /// Whether to use high-performance static JSON for Now Playing data updates.
    /// </summary>
    /// <example>false</example>
    public bool? EnableStaticNowplaying
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(10);
        }
    }

    /// <summary>
    /// Listener Analytics Collection.
    /// </summary>
    public AzuraCastAnalyticsLevel? Analytics
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(11);
        }
    }

    /// <summary>
    /// Check for Updates and Announcements.
    /// </summary>
    /// <example>true</example>
    public bool? CheckForUpdates
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(12);
        }
    }

    /// <summary>
    /// Base Theme for Public Pages.
    /// </summary>
    /// <example>light</example>
    public AzuraCastSupportedTheme? PublicTheme
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(13);
        }
    }

    /// <summary>
    /// Hide Album Art on Public Pages.
    /// </summary>
    /// <example>false</example>
    public bool? HideAlbumArt
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(14);
        }
    }

    /// <summary>
    /// Homepage Redirect URL.
    /// </summary>
    /// <example>https://example.com/</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? HomepageRedirectUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(15);
        }
    }

    /// <summary>
    /// Default Album Art URL.
    /// </summary>
    /// <example>https://example.com/image.jpg</example>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? DefaultAlbumArtUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(16);
        }
    }

    /// <summary>
    /// Attempt to fetch album art from external sources when processing media.
    /// </summary>
    /// <example>false</example>
    public bool? UseExternalAlbumArtWhenProcessingMedia
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(17);
        }
    }

    /// <summary>
    /// Attempt to fetch album art from external sources in API requests.
    /// </summary>
    /// <example>false</example>
    public bool? UseExternalAlbumArtInApis
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(18);
        }
    }

    /// <summary>
    /// An API key to connect to Last.fm services, if provided.
    /// </summary>
    /// <example>SAMPLE-API-KEY</example>
    public string? LastFmApiKey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(19);
        }
    }

    /// <summary>
    /// Hide AzuraCast Branding on Public Pages.
    /// </summary>
    /// <example>false</example>
    public bool? HideProductName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(20);
        }
    }

    /// <summary>
    /// Custom CSS for Public Pages.
    /// </summary>
    public string? PublicCustomCss
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(21);
        }
    }

    /// <summary>
    /// Custom JS for Public Pages.
    /// </summary>
    public string? PublicCustomJs
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(22);
        }
    }

    /// <summary>
    /// Custom CSS for Internal Pages.
    /// </summary>
    public string? InternalCustomCss
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(23);
        }
    }

    /// <summary>
    /// Whether backup is enabled.
    /// </summary>
    /// <example>false</example>
    public bool? BackupEnabled
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(24);
        }
    }

    /// <summary>
    /// The timecode (i.e. 400 for 4:00AM) when automated backups should run.
    /// </summary>
    /// <example>400</example>
    public string? BackupTimeCode
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(25);
        }
    }

    /// <summary>
    /// Whether to exclude media in automated backups.
    /// </summary>
    /// <example>false</example>
    public bool? BackupExcludeMedia
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(26);
        }
    }

    /// <summary>
    /// Number of backups to keep, or infinite if zero/null.
    /// </summary>
    /// <example>2</example>
    public long? BackupKeepCopies
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(27);
        }
    }

    /// <summary>
    /// The storage location ID for automated backups.
    /// </summary>
    /// <example>1</example>
    public long? BackupStorageLocation
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(28);
        }
    }

    /// <summary>
    /// The output format for the automated backup.
    /// </summary>
    /// <example>zip</example>
    public string? BackupFormat
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(29);
        }
    }

    /// <summary>
    /// Temporarily disable all sync tasks.
    /// </summary>
    /// <example>false</example>
    public bool? SyncDisabled
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(30);
        }
    }

    /// <summary>
    /// This installation's external IP.
    /// </summary>
    /// <example>192.168.1.1</example>
    public string? ExternalIp
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(31);
        }
    }

    /// <summary>
    /// The license key for the Maxmind Geolite download.
    /// </summary>
    public string? GeoliteLicenseKey
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(32);
        }
    }

    /// <summary>
    /// Enable e-mail delivery across the application.
    /// </summary>
    /// <example>true</example>
    public bool? MailEnabled
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(33);
        }
    }

    /// <summary>
    /// The name of the sender of system e-mails.
    /// </summary>
    /// <example>AzuraCast</example>
    public string? MailSenderName
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(34);
        }
    }

    /// <summary>
    /// The e-mail address of the sender of system e-mails.
    /// </summary>
    /// <example>example@example.com</example>
    public string? MailSenderEmail
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(35);
        }
    }

    /// <summary>
    /// The host to send outbound SMTP mail.
    /// </summary>
    /// <example>smtp.example.com</example>
    public string? MailSmtpHost
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(36);
        }
    }

    /// <summary>
    /// The port for sending outbound SMTP mail.
    /// </summary>
    /// <example>465</example>
    public long? MailSmtpPort
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(37);
        }
    }

    /// <summary>
    /// The username when connecting to SMTP mail.
    /// </summary>
    /// <example>username</example>
    public string? MailSmtpUsername
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(38);
        }
    }

    /// <summary>
    /// The password when connecting to SMTP mail.
    /// </summary>
    /// <example>password</example>
    public string? MailSmtpPassword
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(39);
        }
    }

    /// <summary>
    /// Whether to use a secure (TLS) connection when sending SMTP mail.
    /// </summary>
    /// <example>true</example>
    public bool? MailSmtpSecure
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(40);
        }
    }

    /// <summary>
    /// The external avatar service to use when fetching avatars.
    /// </summary>
    /// <example>libravatar</example>
    public string? AvatarService
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(41);
        }
    }

    /// <summary>
    /// The default avatar URL.
    /// </summary>
    [SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "The API sends and accepts the URL as a string, with relative values such as /api/station/1/request/1 and empty values that are no absolute URI (2026-12-13).")]
    public string? AvatarDefaultUrl
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(42);
        }
    }

    /// <summary>
    /// ACME (LetsEncrypt) e-mail address.
    /// </summary>
    public string? AcmeEmail
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(43);
        }
    }

    /// <summary>
    /// ACME (LetsEncrypt) domain name(s).
    /// </summary>
    public string? AcmeDomains
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(44);
        }
    }

    /// <summary>
    /// IP Address Source.
    /// </summary>
    public AzuraCastIpSource? IpSource
    {
        get;
        init
        {
            field = value;
            _setProperties.Mark(45);
        }
    }

    bool IAzuraCastRequestBody.IsPropertySet(string jsonPropertyName)
        => jsonPropertyName switch
        {
            "base_url" => _setProperties.IsMarked(0),
            "instance_name" => _setProperties.IsMarked(1),
            "prefer_browser_url" => _setProperties.IsMarked(2),
            "use_radio_proxy" => _setProperties.IsMarked(3),
            "history_keep_days" => _setProperties.IsMarked(4),
            "always_use_ssl" => _setProperties.IsMarked(5),
            "api_access_control" => _setProperties.IsMarked(6),
            "enable_liquidsoap_editing" => _setProperties.IsMarked(7),
            "enable_all_webhooks" => _setProperties.IsMarked(8),
            "filter_local_user_urls" => _setProperties.IsMarked(9),
            "enable_static_nowplaying" => _setProperties.IsMarked(10),
            "analytics" => _setProperties.IsMarked(11),
            "check_for_updates" => _setProperties.IsMarked(12),
            "public_theme" => _setProperties.IsMarked(13),
            "hide_album_art" => _setProperties.IsMarked(14),
            "homepage_redirect_url" => _setProperties.IsMarked(15),
            "default_album_art_url" => _setProperties.IsMarked(16),
            "use_external_album_art_when_processing_media" => _setProperties.IsMarked(17),
            "use_external_album_art_in_apis" => _setProperties.IsMarked(18),
            "last_fm_api_key" => _setProperties.IsMarked(19),
            "hide_product_name" => _setProperties.IsMarked(20),
            "public_custom_css" => _setProperties.IsMarked(21),
            "public_custom_js" => _setProperties.IsMarked(22),
            "internal_custom_css" => _setProperties.IsMarked(23),
            "backup_enabled" => _setProperties.IsMarked(24),
            "backup_time_code" => _setProperties.IsMarked(25),
            "backup_exclude_media" => _setProperties.IsMarked(26),
            "backup_keep_copies" => _setProperties.IsMarked(27),
            "backup_storage_location" => _setProperties.IsMarked(28),
            "backup_format" => _setProperties.IsMarked(29),
            "sync_disabled" => _setProperties.IsMarked(30),
            "external_ip" => _setProperties.IsMarked(31),
            "geolite_license_key" => _setProperties.IsMarked(32),
            "mail_enabled" => _setProperties.IsMarked(33),
            "mail_sender_name" => _setProperties.IsMarked(34),
            "mail_sender_email" => _setProperties.IsMarked(35),
            "mail_smtp_host" => _setProperties.IsMarked(36),
            "mail_smtp_port" => _setProperties.IsMarked(37),
            "mail_smtp_username" => _setProperties.IsMarked(38),
            "mail_smtp_password" => _setProperties.IsMarked(39),
            "mail_smtp_secure" => _setProperties.IsMarked(40),
            "avatar_service" => _setProperties.IsMarked(41),
            "avatar_default_url" => _setProperties.IsMarked(42),
            "acme_email" => _setProperties.IsMarked(43),
            "acme_domains" => _setProperties.IsMarked(44),
            "ip_source" => _setProperties.IsMarked(45),
            _ => true
        };

    [SuppressMessage("Design", "MA0051:Method is too long", Justification = "The method has one statement for each property of the record, and the AzuraCast API sets how many there are (2026-12-25).")]
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(CultureInfo.CurrentCulture, $"BaseUrl = {BaseUrl}");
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
        builder.Append(CultureInfo.CurrentCulture, $", SyncDisabled = {SyncDisabled}");
        builder.Append(CultureInfo.CurrentCulture, $", ExternalIp = {ExternalIp}");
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
