using System;
using System.Collections.Generic;
using System.Linq;

using AzuraCast.NET.ModelGenerator.Model;

namespace AzuraCast.NET.ModelGenerator;

/// <summary>
/// Puts every generated type into the nearest common folder of the operations that use it, directly or through the properties of other types.
/// </summary>
internal sealed class AreaPlanner
{
    private readonly ModelBuilder _builder;
    private readonly GeneratorReport _report;
    private readonly Dictionary<string, SortedSet<string>> _usage = [with(StringComparer.Ordinal)];

    public AreaPlanner(ModelBuilder builder, GeneratorReport report)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(report);

        _builder = builder;
        _report = report;
    }

    /// <summary>
    /// Records that an operation of a folder uses a type, and every type that one uses.
    /// </summary>
    public void AddUsage(string folder, IEnumerable<string> typeNames)
    {
        ArgumentNullException.ThrowIfNull(folder);
        ArgumentNullException.ThrowIfNull(typeNames);

        Stack<string> pending = new(typeNames);
        HashSet<string> visited = [with(StringComparer.Ordinal)];
        while (pending.Count is > 0)
        {
            string name = pending.Pop();
            if (!visited.Add(name))
                continue;

            if (!_usage.TryGetValue(name, out SortedSet<string>? folders))
            {
                folders = [with(StringComparer.Ordinal)];
                _usage[name] = folders;
            }

            folders.Add(folder);
            foreach (string dependency in DependenciesOf(name))
            {
                pending.Push(dependency);
            }
        }
    }

    private IReadOnlySet<string> DependenciesOf(string typeName)
    {
        IReadOnlySet<string>? dependencies = null;
        if (_builder.Objects.TryGetValue(typeName, out ObjectNode? node))
        {
            dependencies = node.Dependencies;
        }
        else if (_builder.Unions.TryGetValue(typeName, out UnionNode? union))
        {
            dependencies = union.Dependencies;
        }

        return dependencies ?? FrozenSets.Ordinal([]);
    }

    /// <summary>
    /// Sets the folder of every type.
    /// </summary>
    public void Assign()
    {
        foreach (ObjectNode node in _builder.Objects.Values)
        {
            node.Folder = FolderOf(node.TypeName);
        }

        foreach (EnumNode node in _builder.Enums.Values)
        {
            node.Folder = FolderOf(node.TypeName);
        }

        foreach (UnionNode node in _builder.Unions.Values)
        {
            node.Folder = FolderOf(node.TypeName);
        }
    }

    private string FolderOf(string typeName)
    {
        FolderOverride? pinned = GeneratorRules.FolderOverrides.FirstOrDefault(entry => typeName.StartsWith(entry.Prefix, StringComparison.Ordinal));
        if (pinned is not null)
        {
            _report.Add("Types pinned to a folder by a family override", typeName + " -> " + pinned.Folder);
            return pinned.Folder;
        }

        return (_usage.TryGetValue(typeName, out SortedSet<string>? folders)) ? CommonFolder(folders) : string.Empty;
    }

    private static string[] SegmentsOf(string folder)
        => (folder.Length is 0) ? [] : folder.Split('/');

    private static string CommonFolder(IEnumerable<string> folders)
    {
        string[]? common = null;
        foreach (string[] segments in folders.Select(SegmentsOf))
        {
            if (common is null)
            {
                common = segments;
                continue;
            }

            int length = 0;
            while (length < common.Length && length < segments.Length && string.Equals(common[length], segments[length], StringComparison.Ordinal))
            {
                length++;
            }

            common = common[..length];
        }

        return (common is null) ? string.Empty : string.Join('/', common);
    }
}
