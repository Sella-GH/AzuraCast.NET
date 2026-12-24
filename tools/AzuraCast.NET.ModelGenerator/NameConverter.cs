using System;
using System.Text;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Turns names of the document into C# names.
/// </summary>
internal static class NameConverter
{
    /// <summary>
    /// Endings whose last <c language="text">s</c> belongs to the singular.
    /// </summary>
    private static readonly string[] SingularEndings = ["ss", "sis", "atus", "ius", "irus", "ocus", "onus", "lias", "Series"];

    /// <summary>
    /// Endings of a plural that adds <c language="text">es</c> to the singular.
    /// </summary>
    private static readonly string[] EsEndings = ["sses", "xes", "tches", "nches", "rches", "shes", "atuses", "iuses", "iruses", "ocuses", "onuses", "liases"];

    /// <summary>
    /// Converts a wire name to PascalCase: every run of letters and digits starts with a capital and keeps its other characters (<c language="text">backendRunning</c> becomes <c language="text">BackendRunning</c>).
    /// </summary>
    public static string ToPascalCase(string wireName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(wireName);

        StringBuilder builder = new(wireName.Length);
        bool startOfWord = true;
        foreach (char character in wireName)
        {
            if (!char.IsAsciiLetterOrDigit(character))
            {
                startOfWord = true;
                continue;
            }

            char next = (startOfWord) ? char.ToUpperInvariant(character) : character;

            builder.Append(next);
            startOfWord = false;
        }

        if (builder.Length is 0)
            throw new InvalidOperationException($"The name {wireName} has no ASCII letter or digit, so it gives no C# name. Correct it with a patch or, for a property, name it in GeneratorRules.PropertyNameOverrides.");

        string name = builder.ToString();
        return (char.IsAsciiDigit(name[0])) ? "Value" + name : name;
    }

    /// <summary>
    /// The type name of a component schema: <c language="text">Api_</c> and the underscores are removed and the prefix is added (<c language="text">Api_NowPlaying_CurrentSong</c> becomes <c language="text">AzuraCastNowPlayingCurrentSong</c>).
    /// </summary>
    public static string ToTypeName(string schemaName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(schemaName);

        string name = (schemaName.StartsWith("Api_", StringComparison.Ordinal))
            ? schemaName["Api_".Length..]
            : schemaName;

        return GeneratorRules.TypePrefix + name.Replace("_", string.Empty, StringComparison.Ordinal);
    }

    /// <summary>
    /// The type name of an enum schema: the singular of <see cref="ToTypeName"/> (<c language="text">PlaylistOrders</c> becomes <c language="text">AzuraCastPlaylistOrder</c>) unless the schema is a listed exception.
    /// </summary>
    public static string ToEnumTypeName(string schemaName)
    {
        string name = ToTypeName(schemaName);
        return (GeneratorRules.PluralEnumExceptions.Contains(schemaName)) ? name : ToSingular(name);
    }

    /// <summary>
    /// The name of a type without the prefix.
    /// </summary>
    public static string WithoutPrefix(string typeName)
        => (typeName.StartsWith(GeneratorRules.TypePrefix, StringComparison.Ordinal))
            ? typeName[GeneratorRules.TypePrefix.Length..]
            : typeName;

    /// <summary>
    /// The name that .NET gives the type of a C# keyword, such as <c language="text">Int64</c> for <see langword="long"/>, or the name itself when it is no keyword.
    /// </summary>
    public static string ToClrName(string typeName)
    {
        return typeName switch
        {
            "long" => "Int64",
            "double" => "Double",
            "bool" => "Boolean",
            "string" => "String",
            _ => typeName
        };
    }

    /// <summary>
    /// The singular of a PascalCase noun by the usual English endings: <c language="text">ies</c> becomes <c language="text">y</c> in a name of more than four letters, an <c language="text">es</c> that the plural adds is cut, and otherwise a trailing <c language="text">s</c>. A noun whose last <c language="text">s</c> belongs to the singular stays as it is.
    /// </summary>
    public static string ToSingular(string name)
    {
        return name switch
        {
            _ when name is not [.., 's'] || EndsWithAny(name, SingularEndings) => name,
            _ when name.Length is > 4 && name.EndsWith("ies", StringComparison.Ordinal) => name[..^3] + "y",
            _ when EndsWithAny(name, EsEndings) => name[..^2],
            _ => name[..^1]
        };
    }

    /// <summary>
    /// The namespace of a folder: <c language="text">Stations/Media</c> becomes <c language="text">AzuraCast.Api.Stations.Media</c>.
    /// </summary>
    public static string ToNamespace(string folder)
        => (folder.Length is 0)
            ? GeneratorRules.RootNamespace
            : GeneratorRules.RootNamespace + "." + folder.Replace('/', '.');

    private static bool EndsWithAny(string name, string[] endings)
        => Array.Exists(endings, ending => name.EndsWith(ending, StringComparison.Ordinal));
}
