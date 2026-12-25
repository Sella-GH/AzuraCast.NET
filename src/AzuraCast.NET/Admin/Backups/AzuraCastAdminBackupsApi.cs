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
    public Task<AzuraCastPage<AzuraCastAdminBackup>> ListPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastAdminBackup>> ListPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastAdminBackup>> builder = new(AdminBackupsOperations.GetBackupsPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postAdminDoBackup")]
    public Task<AzuraCastTaskWithLog> RunAsync(AzuraCastAdminBackupRunCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return RunCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastTaskWithLog> RunCoreAsync(AzuraCastAdminBackupRunCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAdminBackupRunCreateRequest, AzuraCastTaskWithLog> builder = new(AdminBackupsOperations.PostAdminDoBackup);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminBackupsViewLog")]
    public Task<AzuraCastLogContents> GetLogAsync(string logFile, long? position = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(logFile);

        return GetLogCoreAsync(logFile, position, cancellationToken);
    }

    private async Task<AzuraCastLogContents> GetLogCoreAsync(string logFile, long? position, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastLogContents> builder = new(AdminBackupsOperations.AdminBackupsViewLog);
        builder.With(AzuraCastParameterNames.Path, logFile);
        builder.With(AzuraCastParameterNames.Position, position);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("downloadBackup")]
    public Task<AzuraCastDownload> DownloadAsync(string pathEncoded, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(pathEncoded);

        return DownloadCoreAsync(pathEncoded, cancellationToken);
    }

    private async Task<AzuraCastDownload> DownloadCoreAsync(string pathEncoded, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastBinaryContent> builder = new(AdminBackupsOperations.DownloadBackup);
        builder.With(AzuraCastParameterNames.Path, pathEncoded);
        return await context.SendDownloadAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteBackup")]
    public Task DeleteAsync(string pathEncoded, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(pathEncoded);

        return DeleteCoreAsync(pathEncoded, cancellationToken);
    }

    private async Task DeleteCoreAsync(string pathEncoded, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminBackupsOperations.DeleteBackup);
        builder.With(AzuraCastParameterNames.Path, pathEncoded);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
