namespace Documentation.Tests;

internal static class Placeholders
{
    /// <summary>
    /// The placeholder table: a name that a block uses without declaring it needs a row here.
    /// A row is a static property of the class in the text, such as <c language="csharp">public static global::AzuraCast.Api.IAzuraCastClient client => default!;</c>, or a type inside that class.
    /// A local, a parameter or a primary-constructor parameter of a block shadows its row.
    /// Each type is written with <c language="csharp">global::</c>, so a type of a block with the same name cannot take its place.
    /// </summary>
    public const string Source = """
        #nullable enable
        global using static global::DocumentationPlaceholders;

        internal static class DocumentationPlaceholders
        {
            public static global::AzuraCast.Api.IAzuraCastClient client => default!;

            public static global::System.Threading.CancellationToken cancellationToken => default;

            public static global::Microsoft.Extensions.Hosting.HostApplicationBuilder builder => default!;

            public static global::Microsoft.AspNetCore.Builder.WebApplication app => default!;

            public static string apiKey => string.Empty;

            public static global::AzuraCast.Api.IAzuraCastConnectionResolver resolver => default!;

            public static global::AzuraCast.Api.IAzuraCastClientFactory factory => default!;

            public static global::AzuraCast.Api.Stations.IAzuraCastStation byName => default!;

            public static global::AzuraCast.Api.PublicApi.NowPlaying.AzuraCastNowPlaying nowPlaying => default!;

            public static global::System.Collections.Generic.IReadOnlyList<global::AzuraCast.Api.Stations.Queue.AzuraCastStationQueueItem> queue => [];

            public sealed class TraceIdHandler : global::System.Net.Http.DelegatingHandler;

            public sealed class FakeHandler(global::System.Net.HttpStatusCode status, string json) : global::System.Net.Http.HttpMessageHandler
            {
                protected override global::System.Threading.Tasks.Task<global::System.Net.Http.HttpResponseMessage> SendAsync(global::System.Net.Http.HttpRequestMessage request, global::System.Threading.CancellationToken cancellationToken)
                    => throw new global::System.NotSupportedException($"{status} {json}");
            }

            public sealed class AzuraCastHealthCheck(global::AzuraCast.Api.IAzuraCastClient client) : global::Microsoft.Extensions.Diagnostics.HealthChecks.IHealthCheck
            {
                public global::System.Threading.Tasks.Task<global::Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult> CheckHealthAsync(global::Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckContext context, global::System.Threading.CancellationToken cancellationToken = default)
                    => throw new global::System.NotSupportedException(client.ToString());
            }
        }
        """;
}
