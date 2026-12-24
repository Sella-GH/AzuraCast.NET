namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// The kind of JSON token a union case is read from. System.Text.Json selects the case by this kind, so a union may have one case of each kind.
/// </summary>
internal enum JsonTokenKind
{
    Boolean,
    Number,
    String,
    Array,
    Object
}
