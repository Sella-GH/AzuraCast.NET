using System;
using System.Net.Http;

using AzuraCast.Api.Errors;
using AzuraCast.Api.Logging;

using Microsoft.Extensions.Logging;

namespace AzuraCast.Api.Http;

/// <summary>
/// Reports the progress of one upload to the object of the caller, whose failure never changes the upload.
/// </summary>
/// <param name="progress">The object of the caller.</param>
/// <remarks>
/// The sender reports one value after the other, never two at the same time.
/// </remarks>
internal sealed class AzuraCastUploadProgress(IProgress<long> progress)
{
    private long _fileSize;
    private bool _hasWarned;

    /// <summary>
    /// Takes the size of the file that is sent, which <see cref="ReportSucceeded"/> reports.
    /// </summary>
    /// <param name="fileSize">The number of bytes of the file.</param>
    public void ExpectSize(long fileSize)
        => _fileSize = fileSize;

    /// <summary>
    /// Reports the bytes that the server has confirmed.
    /// </summary>
    /// <param name="bytes">The number of bytes of the file up to the end of the last confirmed chunk.</param>
    /// <param name="logger">The logger that takes the warning when the object of the caller throws.</param>
    /// <param name="request">The request whose answer confirmed the bytes, which the warning names.</param>
    public void ReportConfirmed(long bytes, ILogger logger, HttpRequestMessage request)
    {
        ArgumentNullException.ThrowIfNull(logger);
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            progress.Report(bytes);
        }
#pragma warning disable CA1031 // No failure of the caller's object may fail an upload, a cancellation that it throws included (2026-12-23).
        catch (Exception exception)
#pragma warning restore CA1031
        {
            Warn(exception, logger, request);
        }
    }

    /// <summary>
    /// Reports the size of the file, after the upload has succeeded.
    /// </summary>
    /// <param name="logger">The logger that takes the warning when the object of the caller throws.</param>
    /// <param name="request">The last request of the upload, which the warning names.</param>
    public void ReportSucceeded(ILogger logger, HttpRequestMessage request)
        => ReportConfirmed(_fileSize, logger, request);

    private void Warn(Exception failure, ILogger logger, HttpRequestMessage request)
    {
        if (_hasWarned || request.RequestUri is not { } requestUri)
            return;

        _hasWarned = true;
        try
        {
            logger.UploadProgressFailed(request.Method, AzuraCastRequestPath.Get(requestUri), failure.GetType().Name);
        }
#pragma warning disable CA1031, RCS1075 // The block drops any failure of the record on purpose (2026-12-23).
        catch (Exception)
#pragma warning restore CA1031, RCS1075
        {
            // A log provider that throws must not fail an upload.
        }
    }
}
