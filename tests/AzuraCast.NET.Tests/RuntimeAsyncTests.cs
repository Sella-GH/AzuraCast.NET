using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

using Xunit;

namespace AzuraCast.NET.Tests;

/// <summary>
/// Proves which target frameworks compile with runtime async (docs/000-handbook/125-json-and-build-rules.md#runtime-async).
/// The test reads the raw frames, because the text of <see cref="Exception.StackTrace"/> hides the state machine on both frameworks.
/// </summary>
public sealed class RuntimeAsyncTests
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static async Task ThrowsAfterSuspensionAsync()
    {
        await Task.Yield();

        throw new InvalidOperationException("Thrown after a real suspension.");
    }

    private static async Task<MethodBase?[]> CaptureMethodsAsync()
    {
        try
        {
            await ThrowsAfterSuspensionAsync();
        }
        catch (InvalidOperationException ex)
        {
            return [.. new StackTrace(ex, fNeedFileInfo: false).GetFrames().Select(static frame => frame.GetMethod())];
        }

        return [];
    }

    private static bool IsStateMachineOfProbe(MethodBase? method)
        => method is { DeclaringType.Name: { } typeName } && string.Equals(method.Name, "MoveNext", StringComparison.Ordinal) && typeName.StartsWith("<" + nameof(ThrowsAfterSuspensionAsync) + ">", StringComparison.Ordinal);

#if NET11_0_OR_GREATER
    private static bool IsProbeItself(MethodBase? method)
        => method is not null && string.Equals(method.Name, nameof(ThrowsAfterSuspensionAsync), StringComparison.Ordinal) && method.DeclaringType == typeof(RuntimeAsyncTests);

    [Fact]
    public async Task FrameIsTheAsyncMethodItselfAsync()
    {
        MethodBase?[] methods = await CaptureMethodsAsync();

        Assert.Contains(methods, IsProbeItself);
        Assert.DoesNotContain(methods, IsStateMachineOfProbe);
    }
#else
    [Fact]
    public async Task FrameIsTheStateMachineOfTheCompilerAsync()
    {
        MethodBase?[] methods = await CaptureMethodsAsync();

        Assert.Contains(methods, IsStateMachineOfProbe);
    }
#endif
}
