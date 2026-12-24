namespace AzuraCast.Api.Operations;

/// <summary>
/// One path or query parameter of an operation.
/// </summary>
/// <param name="name">The name of the parameter as the document spells it.</param>
/// <param name="location">Where the parameter goes in the request.</param>
/// <param name="isRequired">Whether the document requires the parameter, as it does for every path parameter.</param>
/// <param name="type">The kind of value the parameter takes.</param>
internal sealed class AzuraCastRequestParameter(string name, AzuraCastParameterLocation location, bool isRequired, AzuraCastParameterType type)
{
    /// <summary>
    /// Gets the name of the parameter as the document spells it.
    /// </summary>
    public string Name { get; } = name;

    /// <summary>
    /// Gets where the parameter goes in the request.
    /// </summary>
    public AzuraCastParameterLocation Location { get; } = location;

    /// <summary>
    /// Gets a value that tells whether the document requires the parameter.
    /// </summary>
    public bool IsRequired { get; } = isRequired;

    /// <summary>
    /// Gets the kind of value the parameter takes.
    /// </summary>
    public AzuraCastParameterType Type { get; } = type;
}
