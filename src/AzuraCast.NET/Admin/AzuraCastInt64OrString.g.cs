// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Admin;

/// <summary>
/// A value of the AzuraCast API that is <see cref="long"/> or <see cref="string"/>, first used by <c language="text">Api_Admin_NewApiKey.user</c>.
/// </summary>
/// <remarks>
/// The case <see cref="long"/> is read from a JSON number.
/// AzuraCast accepts this case in a request.
/// The case <see cref="string"/> is read from a JSON string.
/// AzuraCast accepts this case in a request.
/// </remarks>
[SuppressMessage("Design", "CA1815:Override equals and operator equals on value types", Justification = "The compiler writes the struct of a union, which holds one value of a case, and the API has no use for comparing two of them (2026-12-13).")]
public readonly union AzuraCastInt64OrString(long, string);
