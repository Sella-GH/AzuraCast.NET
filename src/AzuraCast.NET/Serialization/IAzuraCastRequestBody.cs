namespace AzuraCast.Api.Serialization;

/// <summary>
/// A request record that tracks which of its properties were set.
/// </summary>
/// <remarks>
/// The JSON context writes only the properties that report <see langword="true"/>.
/// A property that was left out is omitted, and a property set to <see langword="null"/> is sent as <see langword="null"/>.
/// </remarks>
internal interface IAzuraCastRequestBody
{
    /// <summary>
    /// Tells whether the property of the JSON name was set.
    /// </summary>
    /// <param name="jsonPropertyName">The name of the property in the JSON.</param>
    /// <returns><see langword="true"/> when the property is written.</returns>
    public bool IsPropertySet(string jsonPropertyName);
}
