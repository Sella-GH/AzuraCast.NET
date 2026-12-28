using System.Linq;

namespace CodeRules.GuideBlocks;

internal static class ImplicitUsings
{
    public const string FilePath = "ImplicitUsings.g.cs";

    /// <summary>
    /// The namespaces that Microsoft.NET.Sdk.Web imports with ImplicitUsings, from Microsoft.NET.Sdk.CSharp.props and Sdk.Server.props of the .NET SDK.
    /// </summary>
    private static readonly string[] Namespaces =
    [
        "System",
        "System.Collections.Generic",
        "System.IO",
        "System.Linq",
        "System.Net.Http",
        "System.Net.Http.Json",
        "System.Threading",
        "System.Threading.Tasks",
        "Microsoft.AspNetCore.Builder",
        "Microsoft.AspNetCore.Hosting",
        "Microsoft.AspNetCore.Http",
        "Microsoft.AspNetCore.Routing",
        "Microsoft.Extensions.Configuration",
        "Microsoft.Extensions.DependencyInjection",
        "Microsoft.Extensions.Hosting",
        "Microsoft.Extensions.Logging"
    ];

    public static string Source { get; } = string.Join('\n', Namespaces.Select(static name => $"global using global::{name};"));
}
