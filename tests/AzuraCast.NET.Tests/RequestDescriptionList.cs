using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

using AzuraCast.Api.Operations;

namespace AzuraCast.NET.Tests;

/// <summary>
/// The generated request descriptions of every operation, for the tests that go through all of them.
/// </summary>
internal static class RequestDescriptionList
{
    /// <summary>
    /// Reads the descriptions from the generated classes of the library.
    /// </summary>
    /// <returns>One description for each operation, and a second one for the page of each paged list.</returns>
    public static IReadOnlyList<AzuraCastRequestDescription> Collect()
    {
        List<AzuraCastRequestDescription> descriptions = [];
        foreach (Type type in typeof(AzuraCastRequestDescription).Assembly.GetTypes().Where(static type => type.IsAbstract && type.IsSealed && type.Name.EndsWith("Operations", StringComparison.Ordinal)))
        {
            descriptions.AddRange(type.GetProperties(BindingFlags.Public | BindingFlags.Static).Where(static property => typeof(AzuraCastRequestDescription).IsAssignableFrom(property.PropertyType)).Select(static property => property.GetValue(null)).OfType<AzuraCastRequestDescription>());
        }

        return descriptions;
    }
}
