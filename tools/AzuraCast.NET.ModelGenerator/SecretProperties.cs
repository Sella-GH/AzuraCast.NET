using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// The table that says which properties hold a password, a key or a token, which the text of a record leaves out.
/// An entry is a wire name, or a schema and a wire name with a dot between them, which wins over the wire name alone.
/// </summary>
/// <remarks>
/// The library tests compile this file too and check the text of every record against it, so it uses the framework alone.
/// </remarks>
internal static partial class SecretProperties
{
    /// <summary>
    /// The properties that the text of a record leaves out.
    /// </summary>
    public static FrozenSet<string> Secrets { get; } = FrozenSet.ToFrozenSet
    (
        [
            // Passwords.
            "admin_password",
            "admin_pw",
            "app_password",
            "auth_password",
            "basic_auth_password",
            "current_password",
            "mail_smtp_password",
            "new_password",
            "password",
            "relay_pw",
            "sftpPassword",
            "source_password",
            "source_pw",
            "streamer_password",
            "streamer_pw",
            // Keys, among them the private key with its pass phrase and the licence keys.
            "apikey",
            "authhash",
            "dropboxAppKey",
            "geolite_license_key",
            "key",
            "last_fm_api_key",
            "partner_key",
            "s3CredentialKey",
            "sc_license_id",
            "sftpPrivateKey",
            "sftpPrivateKeyPassPhrase",
            "stereo_tool_license_key",
            // Tokens and other secrets. The ID of a GroupMe bot is its credential.
            "access_token",
            "api_secret",
            "bot_id",
            "bot_token",
            "dropboxAppSecret",
            "dropboxAuthToken",
            "s3CredentialSecret",
            "secret",
            "token",
            "verifier",
            // Two-factor and passkey data.
            "attestationObject",
            "clientDataJSON",
            "otp",
            "totp_uri",
            "two_factor_secret",
            // Webhook addresses, which hold a token, and the webhook configuration as raw JSON.
            "config",
            "webhook_url",
            "webhookurl",
            // Set by hand-written records.
            "api_key",
            "session",
            // The values of a change can be any setting, a password among them.
            "Api_Admin_AuditLogChangeset.from",
            "Api_Admin_AuditLogChangeset.to",
            // The generated Liquidsoap configuration holds the passwords of the station.
            "Api_Station_LiquidsoapConfigArea.markup"
        ],
        StringComparer.Ordinal
    );

    /// <summary>
    /// The properties whose name looks like a secret and that the text of a record keeps, each with the reason.
    /// </summary>
    public static FrozenDictionary<string, string> Others { get; } = CreateOthers();

    /// <summary>
    /// Whether the property holds a secret, or <see langword="null"/> when the table has no entry for it.
    /// </summary>
    /// <param name="schema">The schema that declares the property.</param>
    /// <param name="name">The name of the property in the JSON.</param>
    public static bool? Decide(string schema, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schema);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return DecideEntry($"{schema}.{name}") ?? DecideEntry(name);
    }

    private static bool? DecideEntry(string key)
    {
        return key switch
        {
            _ when Secrets.Contains(key) => true,
            _ when Others.ContainsKey(key) => false,
            _ => null
        };
    }

    /// <summary>
    /// Whether the name of a property has a word of a secret, so that the table has to decide it.
    /// </summary>
    /// <param name="name">The name of the property in the JSON.</param>
    public static bool LooksSecret(string name)
        => SecretWord.IsMatch(JsonNamingPolicy.SnakeCaseLower.ConvertName(name));

    private static FrozenDictionary<string, string> CreateOthers()
    {
        Dictionary<string, string> entries = new(StringComparer.Ordinal)
        {
            ["Api_LogType.key"] = "the name of a log",
            ["author"] = "the name of an author",
            ["basic_auth_username"] = "a user name",
            ["code"] = "the number of an error",
            ["country_code"] = "a country",
            ["backup_time_code"] = "a time of day",
            ["hash"] = "identifies a listener and grants nothing",
            ["hasLicense"] = "a switch",
            ["is_bot"] = "a switch",
            ["two_factor_enabled"] = "a switch",
            ["enable_all_webhooks"] = "a switch",
            ["publicKey"] = "the options of a passkey registration, which go to the authenticator",
            ["publicKeys"] = "public keys are public",
            ["custom_config"] = "configuration code that the user writes",
            ["custom_config_top"] = "configuration code that the user writes",
            ["custom_config_pre_playlists"] = "configuration code that the user writes",
            ["custom_config_pre_fade"] = "configuration code that the user writes",
            ["custom_config_pre_live"] = "configuration code that the user writes",
            ["custom_config_bottom"] = "configuration code that the user writes",
            ["frontend_config"] = "configuration text that the user writes",
            ["stereo_tool_configuration_path"] = "a path",
            ["Api_Station_LiquidsoapConfig.config"] = "a list of records, each of which writes its own text",
            // writeOnly marks it, because the server reads it and never sends it.
            ["weight"] = "the position of a file in a playlist"
        };

        return entries.ToFrozenDictionary(StringComparer.Ordinal);
    }

    [GeneratedRegex("pass(word|wd|phrase|_phrase|key)|secret|token|key|auth|hash|credential|private|licen[cs]e|cookie|session|totp|otp|verifier|signature|bearer|jwt|login|recovery|two_factor|attestation|client_data|webhook|config|(^|_)(pw|bot|pin|code|salt)(_|$)", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SecretWord { get; }
}
