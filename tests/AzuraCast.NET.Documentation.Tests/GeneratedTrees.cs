using System.Collections.Generic;
using System.Linq;

namespace AzuraCast.NET.Documentation.Tests;

internal static class GeneratedTrees
{
    public const string ImplicitUsingsPath = "ImplicitUsings.g.cs";
    public const string PlaceholdersPath = "Placeholders.g.cs";

    /// <summary>
    /// The namespaces that Microsoft.NET.Sdk.Web imports with ImplicitUsings, from Microsoft.NET.Sdk.CSharp.props and Sdk.Server.props of the .NET SDK.
    /// </summary>
    public static IReadOnlyList<string> ImplicitUsings { get; } =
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

    public static string ImplicitUsingsSource { get; } = string.Join('\n', ImplicitUsings.Select(static name => $"global using global::{name};"));

    /// <summary>
    /// The placeholder table: a name that a block uses without declaring it needs a row here.
    /// A local, a parameter or a primary-constructor parameter of a block shadows its row.
    /// </summary>
    public const string PlaceholdersSource = """
        #nullable enable
        global using static global::DocumentationPlaceholders;

        internal static class DocumentationPlaceholders
        {
            public static global::AzuraCast.Api.IAzuraCastClient client => default!;

            public static global::System.Threading.CancellationToken cancellationToken => default;

            public static global::Microsoft.Extensions.Hosting.HostApplicationBuilder builder => default!;

            public static global::System.IServiceProvider serviceProvider => default!;

            public static string apiKey => string.Empty;

            public static global::AzuraCast.Api.IAzuraCastConnectionResolver resolver => default!;

            public static global::AzuraCast.Api.IAzuraCastClientFactory factory => default!;

            public static global::System.Uri baseAddress => default!;

            public static global::AzuraCast.Api.Stations.IAzuraCastStation byName => default!;

            public static global::AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlaying nowPlaying => default!;

            public static global::System.Collections.Generic.IReadOnlyList<global::AzuraCast.Api.Stations.Queue.AzuraCastStationQueueItem> queue => [];

            public sealed class TraceIdHandler : global::System.Net.Http.DelegatingHandler;

            public sealed class AzuraCastHealthCheck(global::AzuraCast.Api.IAzuraCastClient client) : global::Microsoft.Extensions.Diagnostics.HealthChecks.IHealthCheck
            {
                public global::System.Threading.Tasks.Task<global::Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult> CheckHealthAsync(global::Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckContext context, global::System.Threading.CancellationToken cancellationToken = default)
                    => throw new global::System.NotSupportedException(client.ToString());
            }
        }
        """;
}
