using System;
using System.Globalization;
using System.Linq;
using System.Reflection;

namespace AzuraCast.NET.Tests.Contract;

/// <summary>
/// Writes the documentation ID that the compiler gives a method in the XML documentation file.
/// </summary>
/// <remarks>
/// See https://learn.microsoft.com/dotnet/csharp/language-reference/xmldoc/#id-strings.
/// </remarks>
internal static class DocumentationId
{
    public static string For(MethodInfo method)
    {
        string arity = (method.IsGenericMethodDefinition)
            ? "``" + method.GetGenericArguments().Length.ToString(CultureInfo.InvariantCulture)
            : string.Empty;

        string name = $"{TypeName(method.DeclaringType!)}.{method.Name}{arity}";
        string parameters = string.Join(',', method.GetParameters().Select(static parameter => TypeName(parameter.ParameterType)));

        return (parameters.Length is 0) ? $"M:{name}" : $"M:{name}({parameters})";
    }

    private static string TypeName(Type type)
    {
        if (type.IsByRef)
            return TypeName(type.GetElementType()!) + "@";

        if (type.IsArray)
            return TypeName(type.GetElementType()!) + "[]";

        if (type.IsGenericParameter)
        {
            string prefix = (type.DeclaringMethod is null) ? "`" : "``";

            return prefix + type.GenericParameterPosition.ToString(CultureInfo.InvariantCulture);
        }

        if (!type.IsGenericType)
            return type.FullName!.Replace('+', '.');

        string definition = type.GetGenericTypeDefinition().FullName!.Replace('+', '.');
        string name = definition[..definition.IndexOf('`', StringComparison.Ordinal)];

        return $"{name}{{{string.Join(',', type.GetGenericArguments().Select(TypeName))}}}";
    }
}
