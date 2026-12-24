// Written by tools/AzuraCast.NET.ModelGenerator. Do not edit by hand.

using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace AzuraCast.Api.Stations.Media;

/// <summary>
/// A value of the AzuraCast API that is <see cref="double"/> or <c language="text">IReadOnlyList&lt;double&gt;</c>, first used by <c language="text">Api_Station_Waveform.data</c>.
/// </summary>
/// <remarks>
/// The case <see cref="double"/> is read from a JSON number.
/// One peak, a value from 0 to 1 when AzuraCast makes the waveform itself.
/// AzuraCast sends and accepts this case.
/// The case <c language="text">IReadOnlyList&lt;double&gt;</c> is read from a JSON array.
/// The peaks of one channel, which the web frontend of AzuraCast writes when it stores a waveform with several channels.
/// AzuraCast sends and accepts this case.
/// </remarks>
[SuppressMessage("Design", "CA1815:Override equals and operator equals on value types", Justification = "The compiler writes the struct of a union, which holds one value of a case, and the API has no use for comparing two of them (2026-12-13).")]
public readonly union AzuraCastDoubleOrDoubleList(double, IReadOnlyList<double>);
