using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Mime;

using AzuraCast.NET.TestSupport;

using Xunit;

namespace AzuraCast.NET.Tests;

public sealed class FixtureLeakTests
{
    [Fact]
    public void NoCommittedFixtureHoldsAKeyAPasswordAnAddressARealEmailDomainOrARealHost()
    {
        List<string> findings = ScanCommittedFixtures();

        Assert.True(findings.Count is 0, string.Join(Environment.NewLine, findings));
    }

    [Theory]
    [InlineData("""{"k":"0123456789abcdef:0123456789abcdef0123456789abcdef"}""", "API key")]
    [InlineData("""{"ip":"10.1.2.3"}""", "IPv4")]
    [InlineData("""{"ip":"fe80::1"}""", "IPv6")]
    [InlineData("""{"ip":"2001:4860::192.0.2.1"}""", "IPv6")]
    [InlineData("""{"mail":"person@mail.test"}""", "e-mail")]
    [InlineData("""{"text":"(name+tag%x@mail.test)"}""", "e-mail")]
    [InlineData("""{"url":"http:\/\/radio.test.invalid\/x"}""", "URL")]
    [InlineData("""{"url":"https://user@radio.test.invalid/x"}""", "URL")]
    [InlineData("""{"text":"playerhttps://radio.test.invalid/x"}""", "URL")]
    [InlineData("""{"text":"2https://radio.test.invalid/x"}""", "URL")]
    [InlineData("""{"id":"1f1f4c98-0eee-6594-9d65-6fc0716feffb"}""", "UUID")]
    [InlineData("""{"link":"https://azuracast.example/login-as/1/AbCdEf0123"}""", "log-in")]
    [InlineData("""{"mail":"person@m\u00fcller.test"}""", "e-mail")]
    [InlineData("""{"source_pw":"abc"}""", "password")]
    [InlineData("""{"changes":"{\"source_pw\": \"abc\"}"}""", "password")]
    [InlineData("""{"field":"source_password","from":"\"<password>\"","to":"\"abc\""}""", "password")]
    [InlineData("""{"apikey":"abc"}""", "password")]
    [InlineData("""{"s3CredentialSecret": "abc"}""", "password")]
    [InlineData("""{"new":"$argon2id$v=19$m=65536"}""", "password")]
    [InlineData("""{"markup":"password = {str_abc|xyz|str_abc}"}""", "password")]
    public void TheScannerFindsASyntheticLeak(string body, string expected)
    {
        IReadOnlyList<string> findings = FixtureLeakScanner.Scan(RecordedFixture.Create("GET", "/api/x", 200, MediaTypeNames.Application.Json, body));

        Assert.Contains(findings, finding => finding.Contains(expected, StringComparison.Ordinal));
    }

    [Fact]
    public void TheScannerAcceptsPlaceholders()
    {
        const string Body = """{"a":"https://azuracast.example/x","b":"192.0.2.1","c":"2001:db8::1","o":"::ffff:192.0.2.1","d":"user1@example.com","e":"https://radio.example/avatar/x","f":"0.0.0.0","g":"<api key>","i":"00000000-0000-4000-8000-000000000001","j":"https://azuracast.example/login-as/1/<token>","h":"2026-12-10T10:20:30+00:00","k":"https://media.example.org/x","l":"https://example.net/x","source_pw":"<password>","password":"","otherapikey":"abc","n":{"field":"source_password","from":"\"\"","to":"\"<password>\""},"m":"password = {str_abc|(PASSWORD)|str_abc}"}""";

        Assert.Empty(FixtureLeakScanner.Scan(RecordedFixture.Create("GET", "/api/x", 200, MediaTypeNames.Application.Json, Body)));
    }

    private static List<string> ScanCommittedFixtures()
    {
        List<string> findings = [];
        foreach (string file in FixtureStore.GetFiles(FixtureFiles.Directory))
        {
            foreach (string finding in FixtureLeakScanner.Scan(FixtureStore.Read(file)))
            {
                findings.Add($"{Path.GetFileName(file)}: {finding}");
            }
        }

        return findings;
    }
}
