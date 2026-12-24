using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Stations.Webhooks;

/// <inheritdoc cref="IAzuraCastStationWebhooksApi"/>
/// <param name="context">What every area of the client holds.</param>
/// <param name="station">The station that the area calls.</param>
internal sealed class AzuraCastStationWebhooksApi(AzuraCastClientContext context, AzuraCastStationRef station) : IAzuraCastStationWebhooksApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getWebhooks")]
    public async Task<IReadOnlyList<AzuraCastStationWebhook>> ListAsync(AzuraCastStationWebhooksListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastStationWebhook>> builder = new(StationsWebhooksOperations.GetWebhooks);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getWebhooks", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastStationWebhook>> ListPageAsync(AzuraCastPageRequest page, AzuraCastStationWebhooksListQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastStationWebhook>> builder = new(StationsWebhooksOperations.GetWebhooksPage);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithSortOrder(AzuraCastSortFields.Name, query?.SortOrder);
        builder.WithPage(page);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getWebhook")]
    public async Task<AzuraCastStationWebhook> GetAsync(long webhookId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationWebhook> builder = new(StationsWebhooksOperations.GetWebhook);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, webhookId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("addWebhook")]
    public async Task<AzuraCastStationWebhook> CreateAsync(AzuraCastStationWebhookCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationWebhookCreateRequest, AzuraCastStationWebhook> builder = new(StationsWebhooksOperations.AddWebhook);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.WithBody(request);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editWebhook")]
    public async Task UpdateAsync(long webhookId, AzuraCastStationWebhookUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastStationWebhookUpdateRequest, AzuraCastStatus> builder = new(StationsWebhooksOperations.EditWebhook);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, webhookId);
        builder.WithBody(request);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteWebhook")]
    public async Task DeleteAsync(long webhookId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsWebhooksOperations.DeleteWebhook);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, webhookId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("cloneWebhook")]
    public async Task<AzuraCastStationWebhook> CloneAsync(long webhookId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStationWebhook> builder = new(StationsWebhooksOperations.CloneWebhook);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, webhookId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationWebhookToggle")]
    public async Task ToggleAsync(long webhookId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(StationsWebhooksOperations.PutStationWebhookToggle);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, webhookId);
        await context.SendStatusAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putStationWebhookTest")]
    public async Task<AzuraCastTaskWithLog> TestAsync(long webhookId, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastTaskWithLog> builder = new(StationsWebhooksOperations.PutStationWebhookTest);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, webhookId);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getWebhookTestLog")]
    public async Task<AzuraCastLogContents> GetTestLogAsync(long webhookId, string logPath, long? position = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(logPath);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastLogContents> builder = new(StationsWebhooksOperations.GetWebhookTestLog);
        builder.With(AzuraCastParameterNames.StationId, station.PathValue);
        builder.With(AzuraCastParameterNames.Id, webhookId);
        builder.With(AzuraCastParameterNames.Path, logPath);
        builder.With(AzuraCastParameterNames.Position, position);
        return await context.SendAsync(station, builder, cancellationToken).ConfigureAwait(false);
    }
}
