using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace AzuraCast.Api.Serialization;

/// <summary>
/// The set of properties of a request record that were set, as a bit per property index.
/// </summary>
/// <remarks>
/// A record keeps it as a field, so a <see langword="with"/> expression copies the bits with the values.
/// </remarks>
[StructLayout(LayoutKind.Auto)]
internal struct RequestPropertySet : IEquatable<RequestPropertySet>
{
    /// <summary>
    /// The number of properties one set can track.
    /// </summary>
    public const int Capacity = 128;

    private ulong _low;
    private ulong _high;

    public static bool operator ==(RequestPropertySet left, RequestPropertySet right)
        => left.Equals(right);

    public static bool operator !=(RequestPropertySet left, RequestPropertySet right)
        => !left.Equals(right);

    /// <summary>
    /// Marks the property of the index as set.
    /// </summary>
    /// <param name="index">The index of the property in its record, from 0.</param>
    public void Mark(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Capacity);

        if (index is < 64)
        {
            _low |= 1UL << index;
        }
        else
        {
            _high |= 1UL << (index - 64);
        }
    }

    /// <summary>
    /// Tells whether the property of the index was marked.
    /// </summary>
    /// <param name="index">The index of the property in its record, from 0.</param>
    /// <returns><see langword="true"/> when <see cref="Mark"/> was called for the index.</returns>
    public readonly bool IsMarked(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Capacity);

        return (index is < 64) ? (_low & (1UL << index)) is not 0 : (_high & (1UL << (index - 64))) is not 0;
    }

    /// <inheritdoc/>
    public readonly bool Equals(RequestPropertySet other)
        => _low == other._low && _high == other._high;

    /// <inheritdoc/>
    public override readonly bool Equals([NotNullWhen(true)] object? obj)
        => obj is RequestPropertySet other && Equals(other);

    /// <inheritdoc/>
    public override readonly int GetHashCode()
        => HashCode.Combine(_low, _high);
}
