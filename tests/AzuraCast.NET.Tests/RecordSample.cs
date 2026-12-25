using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

using AzuraCast.NET.ModelGenerator;
using AzuraCast.NET.Tests.Contract;

namespace AzuraCast.NET.Tests;

/// <summary>
/// A record whose every text and raw JSON property holds a marker of its own, sorted by what the table of secrets says about the property.
/// </summary>
internal sealed class RecordSample
{
    private const BindingFlags Declared = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    private RecordSample(object record)
        => Record = record;

    public object Record { get; }

    /// <summary>
    /// The markers that the text of the record must not hold.
    /// </summary>
    public List<string> Secrets { get; } = [];

    /// <summary>
    /// The markers that the text of the record must hold.
    /// </summary>
    public List<string> Others { get; } = [];

    /// <summary>
    /// The properties whose name looks like a secret and that the table does not decide, which the generator sees for a generated record alone.
    /// </summary>
    public List<string> Undecided { get; } = [];

    /// <summary>
    /// Creates a record without running a constructor, so that a record whose values are checked together is filled in the same way, and writes the markers into it.
    /// </summary>
    /// <param name="type">The type of the record.</param>
    public static RecordSample Fill(Type type)
    {
        RecordSample sample = new(RuntimeHelpers.GetUninitializedObject(type));
        foreach (PropertyInfo property in PropertiesOf(type).Where(static property => IsShownAsItIs(property.PropertyType)))
        {
            string marker = $"marker of {property.DeclaringType!.Name}.{property.Name}.";
            sample.Write(property, marker);

            List<string> markers = (IsSecret(property)) ? sample.Secrets : sample.Others;
            markers.Add(marker);
            if (SecretProperties.LooksSecret(WireNameOf(property)) && DecisionsOf(property).All(static decision => decision is null))
                sample.Undecided.Add($"{property.DeclaringType.Name}.{property.Name}");
        }

        return sample;
    }

    /// <summary>
    /// The text that the compiler writes for a record, without the properties that hold a secret.
    /// </summary>
    public string TextWithoutSecrets()
    {
        Type type = Record.GetType();
        string name = type.Name.Split('`')[0];
        string members = string.Join(", ", PropertiesOf(type)
            .Where(static property => !IsSecret(property))
            .Select(property => string.Create(CultureInfo.CurrentCulture, $"{property.Name} = {property.GetValue(Record)}")));

        return (members.Length is 0) ? $"{name} {{ }}" : $"{name} {{ {members} }}";
    }

    /// <summary>
    /// The entries that the table of secrets can have for the properties of a record: each wire name, and each with its schema before it.
    /// </summary>
    /// <param name="type">The type of the record.</param>
    public static IEnumerable<string> EntriesOf(Type type)
    {
        return PropertiesOf(type).SelectMany(static property =>
        {
            string name = WireNameOf(property);

            return SchemasOf(property.DeclaringType!).Select(schema => $"{schema}.{name}").Append(name);
        });
    }

    /// <summary>
    /// The public properties of a record and of its bases in the order of its text, which names those of a base first and a hidden one of them too.
    /// </summary>
    private static IEnumerable<PropertyInfo> PropertiesOf(Type type)
    {
        IEnumerable<PropertyInfo> inherited = (type.BaseType is { } baseType && baseType != typeof(object))
            ? PropertiesOf(baseType)
            : [];

        return inherited.Concat(type.GetProperties(Declared));
    }

    /// <summary>
    /// Whether the text of the record leaves the property out. A property that holds a record stays, because that record writes its own text.
    /// </summary>
    private static bool IsSecret(PropertyInfo property)
        => property.PropertyType.GetMethod("<Clone>$") is null && DecisionsOf(property).Any(static decision => decision is true);

    private static IEnumerable<bool?> DecisionsOf(PropertyInfo property)
    {
        string name = WireNameOf(property);

        return SchemasOf(property.DeclaringType!).Select(schema => SecretProperties.Decide(schema, name));
    }

    private static bool IsShownAsItIs(Type type)
        => type == typeof(string) || type == typeof(JsonElement) || type == typeof(JsonElement?);

    private static string WireNameOf(PropertyInfo property)
        => property.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name ?? JsonNamingPolicy.SnakeCaseLower.ConvertName(property.Name);

    /// <summary>
    /// The schemas that a generated record is built from, or the name of the type for a hand-written one, which no entry names.
    /// </summary>
    private static string[] SchemasOf(Type type)
    {
        string? key = SchemaTypes.Records.FirstOrDefault(entry => entry.Value.Type == type).Key;

        return (key is null) ? [type.Name] : key.Split(':')[1].Split('+');
    }

    private void Write(PropertyInfo property, string marker)
    {
        object value = (property.PropertyType == typeof(string)) ? marker : JsonElement.Parse($"\"{marker}\"");
        if (property.SetMethod is { } setter)
        {
            setter.Invoke(Record, [value]);
            return;
        }

        FieldInfo field = property.DeclaringType!.GetField($"<{property.Name}>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance)
            ?? throw new InvalidOperationException($"{property.DeclaringType.Name}.{property.Name} has no setter and no backing field, so it cannot be filled.");
        field.SetValue(Record, value);
    }
}
