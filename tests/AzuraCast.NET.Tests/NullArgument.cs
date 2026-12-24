namespace AzuraCast.NET.Tests;

/// <summary>
/// Gives the null that the tests of the argument checks pass.
/// </summary>
internal static class NullArgument
{
    /// <summary>
    /// Gives a null that the nullable annotations forbid, to test an argument check.
    /// </summary>
    /// <typeparam name="T">The type of the argument.</typeparam>
    public static T Of<T>()
        where T : class
#pragma warning disable MA0191 // An argument check is tested with the value that the annotations forbid (2026-12-13).
        => null!;
#pragma warning restore MA0191
}
