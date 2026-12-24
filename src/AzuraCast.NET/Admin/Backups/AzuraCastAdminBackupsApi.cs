using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin.Backups;

/// <inheritdoc cref="IAzuraCastAdminBackupsApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminBackupsApi(AzuraCastClientContext context) : IAzuraCastAdminBackupsApi
{
    /// <inheritdoc/>
    [AzuraCastOperation("getBackups")]
    public async Task<IReadOnlyList<AzuraCastAdminBackup>> ListAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminBackup>> builder = new(AdminBackupsOperations.GetBackups);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getBackups", IsPage = true)]
    public async Task<AzuraCastPage<AzuraCastAdminBackup>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastAdminBackup>> builder = new(AdminBackupsOperations.GetBackupsPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postAdminDoBackup")]
    public async Task<AzuraCastTaskWithLog> RunAsync(AzuraCastAdminBackupRunCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        AzuraCastRequestBuilder<AzuraCastAdminBackupRunCreateRequest, AzuraCastTaskWithLog> builder = new(AdminBackupsOperations.PostAdminDoBackup);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminBackupsViewLog")]
    public async Task<AzuraCastLogContents> GetLogAsync(string logFile, long? position = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(logFile);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastLogContents> builder = new(AdminBackupsOperations.AdminBackupsViewLog);
        builder.With(AzuraCastParameterNames.Path, logFile);
        builder.With(AzuraCastParameterNames.Position, position);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("downloadBackup")]
    public async Task<AzuraCastDownload> DownloadAsync(string pathEncoded, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(pathEncoded);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(AdminBackupsOperations.DownloadBackup);
        builder.With(AzuraCastParameterNames.Path, pathEncoded);
        return await context.SendDownloadAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteBackup")]
    public async Task DeleteAsync(string pathEncoded, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(pathEncoded);

        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminBackupsOperations.DeleteBackup);
        builder.With(AzuraCastParameterNames.Path, pathEncoded);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
