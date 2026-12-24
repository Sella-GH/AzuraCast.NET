// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;

namespace AzuraCast.Api;

/// <summary>
/// The <c language="text">Api_Form_OptionGroup</c> schema of the AzuraCast API.
/// </summary>
public sealed record class AzuraCastFormOptionGroup
{
    /// <summary>
    /// The <c language="text">options</c> property of the AzuraCast API.
    /// </summary>
    public required IReadOnlyList<AzuraCastFormOption> Options { get; init; }

    /// <summary>
    /// The <c language="text">label</c> property of the AzuraCast API.
    /// </summary>
    public required string Label { get; init; }
}
