using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

using AzuraCast.Api.Admin.Backups;
using AzuraCast.Api.Admin.CustomFields;
using AzuraCast.Api.Admin.Debugging;
using AzuraCast.Api.Admin.Roles;
using AzuraCast.Api.Admin.Settings;
using AzuraCast.Api.Admin.Stations;
using AzuraCast.Api.Admin.StorageLocations;
using AzuraCast.Api.Admin.Users;
using AzuraCast.Api.Http;
using AzuraCast.Api.Operations;

namespace AzuraCast.Api.Admin;

/// <inheritdoc cref="IAzuraCastAdminApi"/>
/// <param name="context">What every area of the client holds.</param>
internal sealed class AzuraCastAdminApi(AzuraCastClientContext context) : IAzuraCastAdminApi
{
    /// <inheritdoc/>
    public IAzuraCastAdminSettingsApi Settings { get; } = new AzuraCastAdminSettingsApi(context);

    /// <inheritdoc/>
    public IAzuraCastAdminDebuggingApi Debugging { get; } = new AzuraCastAdminDebuggingApi(context);

    /// <inheritdoc/>
    public IAzuraCastAdminUsersApi Users { get; } = new AzuraCastAdminUsersApi(context);

    /// <inheritdoc/>
    public IAzuraCastAdminRolesApi Roles { get; } = new AzuraCastAdminRolesApi(context);

    /// <inheritdoc/>
    public IAzuraCastAdminStationsApi Stations { get; } = new AzuraCastAdminStationsApi(context);

    /// <inheritdoc/>
    public IAzuraCastAdminStorageLocationsApi StorageLocations { get; } = new AzuraCastAdminStorageLocationsApi(context);

    /// <inheritdoc/>
    public IAzuraCastAdminCustomFieldsApi CustomFields { get; } = new AzuraCastAdminCustomFieldsApi(context);

    /// <inheritdoc/>
    public IAzuraCastAdminBackupsApi Backups { get; } = new AzuraCastAdminBackupsApi(context);

    /// <inheritdoc/>
    [AzuraCastOperation("adminListApiKeys")]
    public async Task<IReadOnlyList<AzuraCastApiKey>> ListApiKeysAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastApiKey>> builder = new(AdminOperations.AdminListApiKeys);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminListApiKeys", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastApiKey>> ListApiKeysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListApiKeysPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastApiKey>> ListApiKeysPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastApiKey>> builder = new(AdminOperations.AdminListApiKeysPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminCreateApiKey")]
    public Task<AzuraCastAccountNewApiKey> CreateApiKeyAsync(AzuraCastAdminApiKeyCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return CreateApiKeyCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastAccountNewApiKey> CreateApiKeyCoreAsync(AzuraCastAdminApiKeyCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAdminApiKeyCreateRequest, AzuraCastAccountNewApiKey> builder = new(AdminOperations.AdminCreateApiKey);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminDeleteApiKey")]
    public Task DeleteApiKeyAsync(string apiKeyId, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(apiKeyId);

        return DeleteApiKeyCoreAsync(apiKeyId, cancellationToken);
    }

    private async Task DeleteApiKeyCoreAsync(string apiKeyId, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.AdminDeleteApiKey);
        builder.With(AzuraCastParameterNames.Id, apiKeyId);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminListLogs")]
    public async Task<AzuraCastAdminLogList> ListLogsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminLogList> builder = new(AdminOperations.AdminListLogs);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminViewLog")]
    public Task<AzuraCastLogContents> GetLogAsync(string logKey, long? position = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(logKey);

        return GetLogCoreAsync(logKey, position, cancellationToken);
    }

    private async Task<AzuraCastLogContents> GetLogCoreAsync(string logKey, long? position, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastLogContents> builder = new(AdminOperations.AdminViewLog);
        builder.With(AzuraCastParameterNames.Key, logKey);
        builder.With(AzuraCastParameterNames.Position, position);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAuditlog")]
    public Task<IReadOnlyList<AzuraCastAuditLog>> ListAuditLogAsync(AzuraCastAdminListAuditLogQuery? query = null, CancellationToken cancellationToken = default)
    {
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return ListAuditLogCoreAsync(query, cancellationToken);
    }

    private async Task<IReadOnlyList<AzuraCastAuditLog>> ListAuditLogCoreAsync(AzuraCastAdminListAuditLogQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAuditLog>> builder = new(AdminOperations.GetAuditlog);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAuditlog", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastAuditLog>> ListAuditLogPageAsync(AzuraCastPageRequest page, AzuraCastAdminListAuditLogQuery? query = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);
        AzuraCastDateRangeArgument.ThrowIfEndWithoutStart(query?.Start, query?.End, nameof(query));

        return ListAuditLogPageCoreAsync(page, query, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastAuditLog>> ListAuditLogPageCoreAsync(AzuraCastPageRequest page, AzuraCastAdminListAuditLogQuery? query, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastAuditLog>> builder = new(AdminOperations.GetAuditlogPage);
        builder.With(AzuraCastParameterNames.Start, query?.Start);
        builder.With(AzuraCastParameterNames.End, query?.End);
        builder.With(AzuraCastParameterNames.SearchPhrase, query?.SearchPhrase);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getServiceDetails")]
    public async Task<IReadOnlyList<AzuraCastAdminServiceData>> ListServicesAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminServiceData>> builder = new(AdminOperations.GetServiceDetails);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("restartService")]
    public Task RestartServiceAsync(string service, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(service);

        return RestartServiceCoreAsync(service, cancellationToken);
    }

    private async Task RestartServiceCoreAsync(string service, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.RestartService);
        builder.With(AzuraCastParameterNames.Service, service);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getServerStats")]
    public async Task<AzuraCastAdminServerStats> GetServerStatsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminServerStats> builder = new(AdminOperations.GetServerStats);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getUpdateStatus")]
    public async Task<AzuraCastAdminUpdateDetails> GetUpdateStatusAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminUpdateDetails> builder = new(AdminOperations.GetUpdateStatus);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putWebUpdate")]
    public async Task StartWebUpdateAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.PutWebUpdate);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminGetRelays")]
    public async Task<IReadOnlyList<AzuraCastRelay>> ListRelaysAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastRelay>> builder = new(AdminOperations.AdminGetRelays);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminGetRelays", IsPage = true)]
    public Task<AzuraCastPage<AzuraCastRelay>> ListRelaysPageAsync(AzuraCastPageRequest page, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(page);

        return ListRelaysPageCoreAsync(page, cancellationToken);
    }

    private async Task<AzuraCastPage<AzuraCastRelay>> ListRelaysPageCoreAsync(AzuraCastPageRequest page, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastPage<AzuraCastRelay>> builder = new(AdminOperations.AdminGetRelaysPage);
        builder.WithPage(page);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("internalGetRelayDetails")]
    public async Task<IReadOnlyList<AzuraCastAdminRelay>> ListRelayStationsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, IReadOnlyList<AzuraCastAdminRelay>> builder = new(AdminOperations.InternalGetRelayDetails);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminSendTestEmail")]
    public Task SendTestEmailAsync(AzuraCastAdminTestMessageCreateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return SendTestEmailCoreAsync(request, cancellationToken);
    }

    private async Task SendTestEmailCoreAsync(AzuraCastAdminTestMessageCreateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastAdminTestMessageCreateRequest, AzuraCastStatus> builder = new(AdminOperations.AdminSendTestEmail);
        builder.WithBody(request);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("putAdminGenerateAcmeCert")]
    public async Task<AzuraCastTaskWithLog> GenerateAcmeCertificateAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastTaskWithLog> builder = new(AdminOperations.PutAdminGenerateAcmeCert);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("adminAcmeViewLog")]
    public Task<AzuraCastLogContents> GetAcmeLogAsync(string logFile, long? position = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(logFile);

        return GetAcmeLogCoreAsync(logFile, position, cancellationToken);
    }

    private async Task<AzuraCastLogContents> GetAcmeLogCoreAsync(string logFile, long? position, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastLogContents> builder = new(AdminOperations.AdminAcmeViewLog);
        builder.With(AzuraCastParameterNames.Path, logFile);
        builder.With(AzuraCastParameterNames.Position, position);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getGeoLite")]
    public async Task<AzuraCastAdminGeoLiteStatus> GetGeoLiteAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminGeoLiteStatus> builder = new(AdminOperations.GetGeoLite);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postGeoLite")]
    public Task<AzuraCastAdminGeoLiteStatus> UpdateGeoLiteAsync(AzuraCastGeoLiteUpdateRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        return UpdateGeoLiteCoreAsync(request, cancellationToken);
    }

    private async Task<AzuraCastAdminGeoLiteStatus> UpdateGeoLiteCoreAsync(AzuraCastGeoLiteUpdateRequest request, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastGeoLiteUpdateRequest, AzuraCastAdminGeoLiteStatus> builder = new(AdminOperations.PostGeoLite);
        builder.WithBody(request);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getShoutcast")]
    public async Task<AzuraCastAdminShoutcastStatus> GetShoutcastAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminShoutcastStatus> builder = new(AdminOperations.GetShoutcast);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postShoutcast")]
    public Task UploadShoutcastAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadShoutcastCoreAsync(content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadShoutcastCoreAsync(Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(AdminOperations.PostShoutcast);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteShoutcast")]
    public async Task DeleteShoutcastAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.DeleteShoutcast);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getRsas")]
    public async Task<AzuraCastAdminRsasStatus> GetRsasAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminRsasStatus> builder = new(AdminOperations.GetRsas);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postRsas")]
    public Task UploadRsasAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadRsasCoreAsync(content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadRsasCoreAsync(Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(AdminOperations.PostRsas);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteRsas")]
    public async Task DeleteRsasAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.DeleteRsas);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postRsasLicense")]
    public Task UploadRsasLicenseAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadRsasLicenseCoreAsync(content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadRsasLicenseCoreAsync(Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(AdminOperations.PostRsasLicense);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteRsasLicense")]
    public async Task DeleteRsasLicenseAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.DeleteRsasLicense);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getStereoTool")]
    public async Task<AzuraCastAdminStereoToolStatus> GetStereoToolAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastAdminStereoToolStatus> builder = new(AdminOperations.GetStereoTool);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postStereoTool")]
    public Task UploadStereoToolAsync(Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadStereoToolCoreAsync(content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadStereoToolCoreAsync(Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(AdminOperations.PostStereoTool);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteStereoTool")]
    public async Task DeleteStereoToolAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.DeleteStereoTool);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getAdminCustomAsset")]
    public Task<AzuraCastUploadedRecordStatus> GetCustomAssetAsync(string assetType, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(assetType);

        return GetCustomAssetCoreAsync(assetType, cancellationToken);
    }

    private async Task<AzuraCastUploadedRecordStatus> GetCustomAssetCoreAsync(string assetType, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastUploadedRecordStatus> builder = new(AdminOperations.GetAdminCustomAsset);
        builder.With(AzuraCastParameterNames.Type, assetType);
        return await context.SendAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("postAdminCustomAsset")]
    public Task UploadCustomAssetAsync(string assetType, Stream content, string fileName, string? mediaType = null, IProgress<long>? progress = null, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(assetType);
        ArgumentNullException.ThrowIfNull(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        return UploadCustomAssetCoreAsync(assetType, content, fileName, mediaType, cancellationToken, progress);
    }

    private async Task UploadCustomAssetCoreAsync(string assetType, Stream content, string fileName, string? mediaType, CancellationToken cancellationToken, IProgress<long>? progress)
    {
        AzuraCastRequestBuilder<AzuraCastMultipartContent, AzuraCastStatus> builder = new(AdminOperations.PostAdminCustomAsset);
        builder.With(AzuraCastParameterNames.Type, assetType);
        builder.WithChunkedFile(AzuraCastParameterNames.File, content, fileName, mediaType, progress);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("deleteAdminCustomAsset")]
    public Task DeleteCustomAssetAsync(string assetType, CancellationToken cancellationToken = default)
    {
        AzuraCastPathArgument.ThrowIfInvalid(assetType);

        return DeleteCustomAssetCoreAsync(assetType, cancellationToken);
    }

    private async Task DeleteCustomAssetCoreAsync(string assetType, CancellationToken cancellationToken)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, AzuraCastStatus> builder = new(AdminOperations.DeleteAdminCustomAsset);
        builder.With(AzuraCastParameterNames.Type, assetType);
        await context.SendStatusAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    [AzuraCastOperation("getPrometheus")]
    public async Task<string> GetPrometheusMetricsAsync(CancellationToken cancellationToken = default)
    {
        AzuraCastRequestBuilder<AzuraCastNoContent, string> builder = new(RootOperations.GetPrometheus);
        return await context.SendTextAsync(station: null, builder, cancellationToken).ConfigureAwait(false);
    }
}
