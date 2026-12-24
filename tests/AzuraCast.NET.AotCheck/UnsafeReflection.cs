using System;

namespace AzuraCast.NET.AotCheck;

/// <summary>
/// Reflection on a type name known only at run time, which native AOT cannot analyse, so it is compiled only with AotCheckUnsafe=true.
/// </summary>
internal static class UnsafeReflection
{
    public static object? Create(string typeName)
    {
        Type? type = Type.GetType(typeName);
        return (type is null) ? null : Activator.CreateInstance(type);
    }
}
