namespace AzuraCast.NET.ModelGenerator.Model;

/// <summary>
/// Who may call an operation. The names are the members of <c language="text">AzuraCastOperationScope</c> in the library.
/// </summary>
internal enum OperationScope
{
    Public,
    Account,
    Admin,
    Station
}
