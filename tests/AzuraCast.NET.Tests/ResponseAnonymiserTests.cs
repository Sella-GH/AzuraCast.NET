using System;
using System.Collections.Generic;

using AzuraCast.NET.Testing;

using Xunit;

namespace AzuraCast.NET.Tests;

public sealed class ResponseAnonymiserTests
{
    private const string ServerHost = "203.0.113.9";
    private const string KeyLiteral = "synthetic-key-of-the-test";

    private static readonly AnonymisationContext Context = new
    (
        new Uri("http://" + ServerHost + ":8080/"),
        KeyLiteral,
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["Radio Synthetic"] = "Station 1",
            ["Radio"] = "Station X",
            ["synthetic_radio"] = "station_1",
            ["Jane Doe"] = "User 1"
        }
    );

    [Fact]
    public void ReplacesThePlainAndTheEscapedOriginOfTheServer()
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise(@"{""a"":""http://203.0.113.9:8080/api"",""b"":""http:\/\/203.0.113.9:8080\/x"",""c"":""https://203.0.113.9:8080/y""}", Context);

        Assert.Equal(@"{""a"":""https://azuracast.example/api"",""b"":""https:\/\/azuracast.example\/x"",""c"":""https://azuracast.example/y""}", result.Text);
        Assert.Equal(3, result.Counts[ResponseAnonymiser.OriginRule]);
    }

    [Fact]
    public void ReplacesABareDnsHostOfTheServer()
    {
        AnonymisationContext context = new(new Uri("http://radio.test.invalid/"), apiKey: null);

        AnonymisationResult result = ResponseAnonymiser.Anonymise("Host: radio.test.invalid", context);

        Assert.Equal("Host: azuracast.example", result.Text);
    }

    [Fact]
    public void ReplacesTheKeyOfTheRecordingAndAnythingOfTheShapeOfAKey()
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise($"{KeyLiteral} and 0123456789abcdef:0123456789abcdef0123456789abcdef.", Context);

        Assert.Equal("<api key> and <api key>.", result.Text);
        Assert.Equal(2, result.Counts[ResponseAnonymiser.ApiKeyRule]);
    }

    [Fact]
    public void NumbersDistinctEmailAddressesStablyAndKeepsDocumentationDomains()
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise("a@mail.test b@mail.test a@mail.test kept@example.org", Context);

        Assert.Equal("user1@example.com user2@example.com user1@example.com kept@example.org", result.Text);
        Assert.Equal(3, result.Counts[ResponseAnonymiser.EmailRule]);
    }

    [Fact]
    public void ReplacesKnownNamesLongestFirst()
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise("Radio Synthetic by Jane Doe at synthetic_radio and Radio", Context);

        Assert.Equal("Station 1 by User 1 at station_1 and Station X", result.Text);
        Assert.Equal(4, result.Counts[ResponseAnonymiser.NameRule]);
    }

    [Fact]
    public void ReplacesIpAddressesWithDocumentationAddressesAndKeepsTheOthers()
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise("10.1.2.3 10.1.2.4 10.1.2.3 0.0.0.0 198.51.100.7 999.1.1.1 1.2.3 1.2.3.4.5 fe80::1 2001:db8::5 :: 12:30:45", Context);

        Assert.Equal("192.0.2.1 192.0.2.2 192.0.2.1 0.0.0.0 198.51.100.7 999.1.1.1 1.2.3 1.2.3.4.5 2001:db8::1 2001:db8::5 :: 12:30:45", result.Text);
        Assert.Equal(3, result.Counts[ResponseAnonymiser.Ipv4Rule]);
        Assert.Equal(1, result.Counts[ResponseAnonymiser.Ipv6Rule]);
    }

    [Fact]
    public void ReplacesTheKeyThatTheLiquidsoapConfigurationHoldsForTheStation()
    {
        const string Markup = """{"markup":"settings.azuracast.api_key := {str_kfkej|0123abcd|str_kfkej}"}""";

        AnonymisationResult result = ResponseAnonymiser.Anonymise(Markup, Context);

        Assert.Equal("""{"markup":"settings.azuracast.api_key := {str_kfkej|<password>|str_kfkej}"}""", result.Text);
        Assert.Equal(1, result.Counts[ResponseAnonymiser.PasswordRule]);
    }

    [Fact]
    public void ReplacesThePasswordsOfAStationAndKeepsNullValues()
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise(@"{""admin_pw"":""synthetic-pw"",""source_pw"":""a\""b"",""relay_pw"" : ""x"",""streamer_source_pw"":""y"",""other_pw"":null,""port"":8000}", Context);

        Assert.Equal(@"{""admin_pw"":""<password>"",""source_pw"":""<password>"",""relay_pw"" : ""<password>"",""streamer_source_pw"":""<password>"",""other_pw"":null,""port"":8000}", result.Text);
        Assert.Equal(4, result.Counts[ResponseAnonymiser.PasswordRule]);
    }

    [Theory]
    [InlineData("""{"mail_smtp_password":"a/b","s3CredentialSecret":"c","sftpPassword":"d","geolite_license_key":"e","password":""}""", """{"mail_smtp_password":"<password>","s3CredentialSecret":"<password>","sftpPassword":"<password>","geolite_license_key":"<password>","password":""}""", 4)]
    [InlineData(""" "{\"source_pw\": \"abc\",\"port\": 1}" """, """ "{\"source_pw\": \"<password>\",\"port\": 1}" """, 1)]
    [InlineData(""" "{\"password\":\"a\\\"b\\\\c\u00fc\",\"port\":1}" """, """ "{\"password\":\"<password>\",\"port\":1}" """, 1)]
    [InlineData("""{"new":"$argon2id$v=19$m=65536,t=4,p=1$c2FsdA$aGFz\/aA"}""", """{"new":"<password>"}""", 1)]
    [InlineData("""{"token":"a","apikey":"b","partner_key":"c","token_type":"d"}""", """{"token":"<password>","apikey":"<password>","partner_key":"<password>","token_type":"d"}""", 3)]
    [InlineData("""[{"field":"source_password","from":"\"a\\\"b\"","to":"\"c\\u00fc\""},{"field":"name","from":"null","to":"\"d\""}]""", """[{"field":"source_password","from":"\"<password>\"","to":"\"<password>\""},{"field":"name","from":"null","to":"\"d\""}]""", 2)]
    [InlineData("""{"field":"sftpPassword","from":"null","to":"\"a\""}""", """{"field":"sftpPassword","from":"null","to":"\"<password>\""}""", 1)]
    [InlineData("password = {str_abc|x}y|z|str_abc}", "password = {str_abc|<password>|str_abc}", 1)]
    [InlineData("password = {str_abc|xyz|str_abc}, password = {str_abc|(PASSWORD)|str_abc}", "password = {str_abc|<password>|str_abc}, password = {str_abc|(PASSWORD)|str_abc}", 1)]
    public void ReplacesAPasswordInEveryPlaceThatHoldsOne(string text, string expected, int count)
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise(text, Context);

        Assert.Equal(expected, result.Text);
        Assert.Equal(count, result.Counts[ResponseAnonymiser.PasswordRule]);
    }

    [Theory]
    [InlineData("""{"name":"Radio K\u00f6ln\/West"}""")]
    [InlineData("""{"name":"Radio Köln/West"}""")]
    [InlineData("""{"name":"Radio K\\u00f6ln/West"}""")]
    public void ReplacesANameInEverySpellingOfAnAnswer(string text)
    {
        Dictionary<string, string> names = new(StringComparer.Ordinal) { ["Radio Köln/West"] = "Station 1", ["DJ \"Max\""] = "User 1" };
        AnonymisationContext context = new(new Uri("http://203.0.113.9/"), apiKey: null, names);

        Assert.Equal("""{"name":"Station 1"}""", ResponseAnonymiser.Anonymise(text, context).Text);
        Assert.Equal("""{"name":"User 1"}""", ResponseAnonymiser.Anonymise("""{"name":"DJ \"Max\""}""", context).Text);
        Assert.Equal("""{"to":"\"User 1\""}""", ResponseAnonymiser.Anonymise("""{"to":"\"DJ \\\"Max\\\"\""}""", context).Text);
    }

    [Theory]
    [InlineData("jürgen@firma.test")]
    [InlineData("jane@müller.test")]
    [InlineData(@"jane@m\u00fcller.test")]
    [InlineData(@"j\\u00fcrgen@m\\u00fcller.test")]
    public void ReplacesAnEmailAddressWithLettersBeyondAscii(string address)
        => Assert.Equal("user1@example.com", ResponseAnonymiser.Anonymise(address, Context).Text);

    [Fact]
    public void ReplacesTheLongerOfTwoOriginsWithTheSameStartFirst()
    {
        AnonymisationContext context = new(new Uri("http://radio/"), apiKey: null, additionalOrigins: [new Uri("https://radio.test.invalid/")]);

        Assert.Equal("https://azuracast.example/a https://azuracast.example/b", ResponseAnonymiser.Anonymise("https://radio.test.invalid/a http://radio/b", context).Text);
    }

    [Theory]
    [InlineData("::ffff:172.18.0.1", "::ffff:192.0.2.1")]
    [InlineData("2001:4860::172.18.0.1", "2001:db8::1")]
    [InlineData("2001:4860::192.0.2.1", "2001:db8::1")]
    [InlineData("2001:db8::192.0.2.1", "2001:db8::192.0.2.1")]
    public void ReplacesAnIpv6AddressThatEndsWithAnIpv4Address(string text, string expected)
        => Assert.Equal(expected, ResponseAnonymiser.Anonymise(text, Context).Text);

    [Fact]
    public void ReplacesTheSecretOfATwoFactorRegistrationInTheBodyAndInTheUri()
    {
        AnonymisationResult result = ResponseAnonymiser.Anonymise(@"{""secret"":""ABC234XYZ"",""totp_uri"":""otpauth://totp/AzuraCast?image=x&issuer=AzuraCast&secret=ABC234XYZ""}", Context);

        Assert.Equal(@"{""secret"":""<secret>"",""totp_uri"":""otpauth://totp/AzuraCast?image=x&issuer=AzuraCast&secret=<secret>""}", result.Text);
        Assert.Equal(2, result.Counts[ResponseAnonymiser.SecretRule]);
    }

    [Fact]
    public void ReplacesTheIdOfTheKeyTheTokenOfALoginLinkAndUuidsAndFurtherOrigins()
    {
        AnonymisationContext context = new(new Uri("http://203.0.113.9/"), "0123456789abcdef:secretpart", additionalOrigins: [new Uri("http://radio.test.invalid:8000/")]);
        const string Text = @"{""id"":""0123456789abcdef"",""l"":""http:\/\/203.0.113.9\/login-as\/1\/AbC_d-9"",""u"":""1f1f4c98-0eee-6594-9d65-6fc0716feffb"",""v"":""1F1F4C98-0EEE-6594-9D65-6FC0716FEFFB"",""w"":""2f1f4c98-0eee-6594-9d65-6fc0716feffb"",""s"":""http://radio.test.invalid:8000/listen"",""b"":""radio.test.invalid""}";

        AnonymisationResult result = ResponseAnonymiser.Anonymise(Text, context);

        Assert.Equal(@"{""id"":""<api key id>"",""l"":""https:\/\/azuracast.example\/login-as\/1\/<token>"",""u"":""00000000-0000-4000-8000-000000000001"",""v"":""00000000-0000-4000-8000-000000000001"",""w"":""00000000-0000-4000-8000-000000000002"",""s"":""https://azuracast.example/listen"",""b"":""azuracast.example""}", result.Text);
        Assert.Equal(1, result.Counts[ResponseAnonymiser.TokenRule]);
        Assert.Equal(3, result.Counts[ResponseAnonymiser.UuidRule]);
    }

    [Fact]
    public void ReplacesTheAvatarServiceOfAnAccountWithItsPlaceholderHost()
    {
        const string Text = @"{""url_32"":""https://seccdn.libravatar.org/avatar/e64c7d89f26bd1972efa854d13d7dd61?d=https%3A%2F%2Fwww.azuracast.com%2Fimg%2Favatar.png&amp;size=32"",""service_url"":""https://libravatar.org""}";

        AnonymisationResult result = ResponseAnonymiser.Anonymise(Text, Context);

        Assert.Equal(@"{""url_32"":""https://avatar.example/avatar/00000000000000000000000000000000?size=32"",""service_url"":""https://avatar.example""}", result.Text);
        Assert.Equal(2, result.Counts[ResponseAnonymiser.AvatarRule]);
    }

    [Theory]
    [InlineData("https://seccdn.libravatar.org/avatar/0123abc?d=mm&size=64", "https://avatar.example/avatar/00000000000000000000000000000000?size=64")]
    [InlineData("https://libravatar.org/avatar/0123abc?d=mm", "https://avatar.example/avatar/00000000000000000000000000000000")]
    [InlineData("https://libravatar.org/avatar/0123abc", "https://avatar.example/avatar/00000000000000000000000000000000")]
    [InlineData(@"https:\/\/seccdn.libravatar.org\/avatar\/0123abc?d=mm&amp;size=64", "https://avatar.example/avatar/00000000000000000000000000000000?size=64")]
    public void ReplacesTheHashOfAnAvatarInEveryFormOfTheAddress(string address, string expected)
        => Assert.Equal(expected, ResponseAnonymiser.Anonymise(address, Context).Text);

    [Fact]
    public void ReplacesTheUploadTimeInTheFileNameOfAnUploadedAsset()
    {
        const string Text = @"{""art"":""/static/uploads/album_art.1797531137.png"",""other"":""/static/uploads/background.42.jpg"",""cover"":""/static/img/generic_song.jpg""}";

        AnonymisationResult result = ResponseAnonymiser.Anonymise(Text, Context);

        Assert.Equal(@"{""art"":""/static/uploads/album_art.1797523855.png"",""other"":""/static/uploads/background.1797523855.jpg"",""cover"":""/static/img/generic_song.jpg""}", result.Text);
        Assert.Equal(2, result.Counts[ResponseAnonymiser.AssetTimeRule]);
    }

    [Fact]
    public void ReplacesTheUploadTimeInAnAssetWhoseSlashesAreEscapedLikeInAWebhookPayload()
    {
        const string Text = @"{""art"":""https:\/\/azuracast.example\/static\/uploads\/album_art.1797531137.png"",""streamer"":""\/api\/station\/9\/streamer\/9\/art-1797534128.jpg"",""waveform"":""\/api\/station\/9\/waveform\/944cae03be361a4e25a81508-1797534111.json""}";

        AnonymisationResult result = ResponseAnonymiser.Anonymise(Text, Context);

        Assert.Equal(@"{""art"":""https:\/\/azuracast.example\/static\/uploads\/album_art.1797523855.png"",""streamer"":""\/api\/station\/9\/streamer\/9\/art-1797523855.jpg"",""waveform"":""\/api\/station\/9\/waveform\/944cae03be361a4e25a81508-1797523855.json""}", result.Text);
        Assert.Equal(3, result.Counts[ResponseAnonymiser.AssetTimeRule]);
    }

    [Fact]
    public void ReplacesTheUploadTimeInTheArtAndTheWaveformOfAFileAndInTheArtOfAStreamer()
    {
        const string Text = @"{""streamer"":""/api/station/1/streamer/9/art-1797534128.jpg"",""art"":""/api/station/1/art/944cae03be361a4e25a81508-1797534111.jpg"",""waveform"":""/api/station/1/waveform/944cae03be361a4e25a81508-1797534111.json"",""none"":""/api/station/1/waveform/944cae03be361a4e25a81508-0.json"",""path"":""/api/station/1/art/18""}";

        AnonymisationResult result = ResponseAnonymiser.Anonymise(Text, Context);

        Assert.Equal(@"{""streamer"":""/api/station/1/streamer/9/art-1797523855.jpg"",""art"":""/api/station/1/art/944cae03be361a4e25a81508-1797523855.jpg"",""waveform"":""/api/station/1/waveform/944cae03be361a4e25a81508-1797523855.json"",""none"":""/api/station/1/waveform/944cae03be361a4e25a81508-0.json"",""path"":""/api/station/1/art/18""}", result.Text);
        Assert.Equal(3, result.Counts[ResponseAnonymiser.AssetTimeRule]);
    }

    [Fact]
    public void LeavesPublicServiceHostsAndPlainTextAlone()
    {
        const string Text = @"{""avatar"":""https://www.gravatar.com/avatar/x"",""version"":""0.24.1"",""time"":""2026-12-10T10:20:30+00:00""}";

        AnonymisationResult result = ResponseAnonymiser.Anonymise(Text, Context);

        Assert.Equal(Text, result.Text);
        Assert.Empty(result.Counts);
    }
}
