using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

using AzuraCast.Api;
using AzuraCast.Api.Serialization;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// Every enum of the context writes the wire value of each member and reads it back.
/// </summary>
public sealed class EnumWireValueTests
{
    public static TheoryData<Type> RegisteredEnums
        => [.. typeof(AzuraCastReleaseChannel).Assembly.GetExportedTypes().Where(static type => type.IsEnum && (AzuraCastJsonContext.Default.GetTypeInfo(type) is not null)).OrderBy(static type => type.FullName, StringComparer.Ordinal)];

    [Theory]
    [MemberData(nameof(RegisteredEnums))]
    public void EachMemberWritesItsWireValueAndReadsItBack(Type enumType)
    {
        ArgumentNullException.ThrowIfNull(enumType);

        JsonTypeInfo typeInfo = AzuraCastJsonContext.Default.GetTypeInfo(enumType)!;
        bool writesNumbers = (enumType.GetCustomAttribute<JsonConverterAttribute>()?.ConverterType is { IsGenericType: true } converter) && (converter.GetGenericTypeDefinition() == typeof(JsonNumberEnumConverter<>));
        HashSet<string> written = [with(StringComparer.Ordinal)];

        foreach (FieldInfo member in enumType.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            object value = member.GetValue(null)!;
            string expected = (writesNumbers)
                ? Convert.ToInt64(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture)
                : $"\"{JsonEncodedText.Encode(member.GetCustomAttribute<JsonStringEnumMemberNameAttribute>()?.Name ?? member.Name)}\"";

            string json = JsonSerializer.Serialize(value, typeInfo);

            Assert.Equal(expected, json);
            Assert.True(written.Add(json), $"{enumType.Name}.{member.Name} writes {json}, which another member writes too.");
            Assert.Equal(value, JsonSerializer.Deserialize(json, typeInfo));
        }
    }
}
