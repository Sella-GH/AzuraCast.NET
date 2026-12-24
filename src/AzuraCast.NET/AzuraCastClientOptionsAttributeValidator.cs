using Microsoft.Extensions.Options;

namespace AzuraCast.Api;

/// <summary>
/// Checks the data annotations of <see cref="AzuraCastClientOptions"/>, in code that the options generator writes.
/// </summary>
[OptionsValidator]
internal sealed partial class AzuraCastClientOptionsAttributeValidator : IValidateOptions<AzuraCastClientOptions>;
