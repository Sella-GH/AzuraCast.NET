using System;
using System.Collections.Generic;

using Microsoft.Extensions.Options;

namespace AzuraCast.Api;

/// <summary>
/// Checks the options of one instance as a whole, so every failure names the instance and the option.
/// </summary>
/// <remarks>
/// The checks are the data annotations of <see cref="AzuraCastClientOptions"/>, an <c language="text">http://</c> address without <see cref="AzuraCastClientOptions.AllowInsecureHttp"/> and the order of the two request timeouts.
/// The rules that one property decides alone are in its setter.
/// No message holds the value of the key.
/// </remarks>
internal sealed class AzuraCastClientOptionsValidator : IValidateOptions<AzuraCastClientOptions>
{
    private readonly AzuraCastClientOptionsAttributeValidator _attributes = new();

    /// <inheritdoc/>
    public ValidateOptionsResult Validate(string? name, AzuraCastClientOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        string instance = name ?? Options.DefaultName;
        List<string> failures = [];
        ValidateOptionsResult annotations = _attributes.Validate(name, options);
        if (annotations.Failed)
        {
            foreach (string failure in annotations.Failures ?? [])
            {
                failures.Add($"The instance '{instance}' has invalid options: {failure}");
            }
        }

        if (options.BaseAddress is not null)
        {
            try
            {
                _ = options.ToConnection();
            }
            catch (ArgumentException exception)
            {
                failures.Add($"The option {nameof(AzuraCastClientOptions.BaseAddress)} of the instance '{instance}' is invalid: {AzuraCastOptionFailure.GetReason(exception)}");
            }
        }

        if (options.TotalRequestTimeout < options.AttemptTimeout)
            failures.Add($"The option {nameof(AzuraCastClientOptions.TotalRequestTimeout)} of the instance '{instance}' must not be shorter than {nameof(AzuraCastClientOptions.AttemptTimeout)}.");

        return (failures.Count is 0) ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }
}
