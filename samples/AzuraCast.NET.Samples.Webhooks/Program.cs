using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

using AzuraCast.Api.Errors;
using AzuraCast.Api.PublicApi.NowPlaying;
using AzuraCast.Api.Stations.Webhooks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AzuraCast.NET.Samples.Webhooks;

internal sealed class Program
{
    private Program()
    { }

    /// <summary>
    /// The most bytes of a request body that the server reads, far above the size of a now-playing object.
    /// </summary>
    private const long MaxBodySize = AzuraCastWebhookPayload.DefaultMaxBytes;

    public static async Task Main(string[] args)
    {
        await using WebApplication app = CreateApplication(args);

        byte[] expected = Encoding.UTF8.GetBytes(app.Configuration["Webhook:Secret"] ?? string.Empty);
        if (expected.Length is 0)
        {
            app.Logger.SecretMissing();
            Environment.ExitCode = 1;
            return;
        }

        // A RequestDelegate binds no parameters, so the endpoint needs neither reflection nor the request delegate generator.
        app.MapPost("/webhooks/azuracast/{secret}", async context =>
        {
            string secret = context.Request.RouteValues["secret"] as string ?? string.Empty;
            if (!CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(secret), expected))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }

            try
            {
                AzuraCastNowPlaying payload = await AzuraCastWebhookPayload.ParseAsync(context.Request.Body, cancellationToken: context.RequestAborted);
                app.Logger.WebhookReceived(payload.Station.Shortcode, payload.IsOnline, payload.Live.IsLive);
                context.Response.StatusCode = StatusCodes.Status204NoContent;
            }
            catch (AzuraCastResponseFormatException)
            {
                app.Logger.BodyRejected();
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
            }
            catch (BadHttpRequestException exception)
            {
                app.Logger.BodyRejected();
                context.Response.StatusCode = exception.StatusCode;
            }
        });

        await app.RunAsync();
    }

    private static WebApplication CreateApplication(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
        ServiceProviderOptions validation = new()
        {
            ValidateScopes = true,
            ValidateOnBuild = true
        };
        builder.Host.UseServiceProviderFactory(new DefaultServiceProviderFactory(validation));
        builder.Configuration.AddUserSecrets<Program>(optional: true);

        // The secret is part of the URL, and the request log of the framework writes the URL.
        builder.Logging.AddFilter("Microsoft.AspNetCore", LogLevel.Warning);
        builder.WebHost.ConfigureKestrel(static options => options.Limits.MaxRequestBodySize = MaxBodySize);

        return builder.Build();
    }
}
