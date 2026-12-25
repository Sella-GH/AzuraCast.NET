using System;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.Settings;

/// <inheritdoc cref="IAzuraCastAdminSettingsApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminSettingsApi(AzuraCastClientContext context) : IAzuraCastAdminSettingsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getSettings")]
    public async Task<AzuraCastSettings> GetAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastSettings> builder = new(AdminSettingsOperations.GetSettings);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("editSettings")]
    public Task UpdateAsync(AzuraCastSettingsUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateCoreAsync(request, cancellationToken);
    }

    private async Task UpdateCoreAsync(AzuraCastSettingsUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastSettingsUpdateRequest, AzuraCastStatus> builder = new(AdminSettingsOperations.EditSettings);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
