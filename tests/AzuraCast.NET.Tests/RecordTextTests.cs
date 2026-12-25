using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

using AzuraCast.Api;
using AzuraCast.Api.Account;
using AzuraCast.NET.ModelGenerator;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// The text of every public record of the library against the table of secrets: it leaves out passwords, keys and tokens and keeps the other properties.
/// </summary>
public sealed class RecordTextTests
{
    public static TheoryData<Type> Records()
        => [.. PublicRecords()];

    /// <summary>
    /// Every record but the connection and the passkey registration, which say that they hold a value that they do not show.
    /// </summary>
    public static TheoryData<Type> RecordsWithoutPlaceholder()
        => [.. PublicRecords().Where(static type => type != typeof(AzuraCastConnection) && type != typeof(AzuraCastPasskeyRegistration))];

    public static TheoryData<string> Entries()
        => [.. SecretProperties.Secrets.Concat(SecretProperties.Others.Keys).Order(StringComparer.Ordinal)];

    [Theory]
    [MemberData(nameof(Records))]
    public void TheTextOfARecordLeavesOutItsSecretsAndKeepsTheRest(Type type)
    {
        RecordSample sample = RecordSample.Fill(type);

        string text = string.Create(CultureInfo.CurrentCulture, $"{sample.Record}");

        Assert.All(sample.Secrets, marker => Assert.DoesNotContain(marker, text, StringComparison.Ordinal));
        Assert.All(sample.Others, marker => Assert.Contains(marker, text, StringComparison.Ordinal));
        Assert.Empty(sample.Undecided);
    }

    [Theory]
    [MemberData(nameof(RecordsWithoutPlaceholder))]
    public void TheTextOfARecordHasTheFormOfTheCompilerWithoutTheSecrets(Type type)
    {
        RecordSample sample = RecordSample.Fill(type);

        string text = string.Create(CultureInfo.CurrentCulture, $"{sample.Record}");

        Assert.Equal(sample.TextWithoutSecrets(), text);
    }

    [Theory]
    [MemberData(nameof(Entries))]
    public void AnEntryOfTheTableNamesAPropertyOfARecord(string entry)
        => Assert.Contains(entry, PublicRecords().SelectMany(RecordSample.EntriesOf), StringComparer.Ordinal);

    private static IEnumerable<Type> PublicRecords()
    {
        return typeof(AzuraCastConnection).Assembly.GetExportedTypes()
            .Where(static type => !type.IsAbstract && type.GetMethod("<Clone>$") is not null)
            .Select(static type => (type.IsGenericTypeDefinition) ? type.MakeGenericType(typeof(string)) : type)
            .OrderBy(static type => type.FullName, StringComparer.Ordinal);
    }
}
