using System;
using System.Net.Mime;
#if NET11_0_OR_GREATER
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
#else
using AzuraCast.Api.Http;
#endif

using Xunit;

namespace AzuraCast.NET.Tests.Http;

/// <summary>
/// The media type that an upload without one sends: the framework's <c language="text">MediaTypeMap</c> on net11.0 and the library's copy of it on net10.0, which answer alike.
/// </summary>
public sealed class HttpMediaTypeMapTests
{
    [Theory]
    [InlineData("Rock & Roll.mp3", RecordedKit.AudioType)]
    [InlineData("music/station/cover.PNG", MediaTypeNames.Image.Png)]
    [InlineData("playlist.m3u", "audio/x-mpegurl")]
    [InlineData(".flac", "audio/flac")]
    [InlineData("ogg", "audio/ogg")]
    public void AKnownExtensionGivesItsMediaType(string pathOrExtension, string mediaType)
        => Assert.Equal(mediaType, MediaTypeMap.GetMediaType(pathOrExtension));

    [Theory]
    [InlineData("song.unknown")]
    [InlineData("README")]
    [InlineData("song.")]
    [InlineData("")]
    public void AnUnknownOrMissingExtensionGivesNoMediaType(string pathOrExtension)
        => Assert.Null(MediaTypeMap.GetMediaType(pathOrExtension));

    [Fact]
    public void ANullPathIsRefused()
        => Assert.Throws<ArgumentNullException>("pathOrExtension", static () => MediaTypeMap.GetMediaType(NullArgument.Of<string>()));

#if NET11_0_OR_GREATER
    [Fact]
    public async Task TheCopyForNet10HoldsEveryEntryOfTheFrameworkAndNoOtherAsync()
    {
        string source = await File.ReadAllTextAsync(Path.Join(AppContext.BaseDirectory, "LibrarySource", "Http", "MediaTypeMap.cs"), TestContext.Current.CancellationToken);

        // An entry reads ["<extension>"] = "<media type>", so the quotes split it into five parts, with the extension second and the media type fourth.
        Dictionary<string, string> copy = source.Split('\n')
            .Select(static line => line.Trim().Split('"'))
            .Where(static parts => parts is ["[", _, "] = ", _, _])
            .ToDictionary(static parts => parts[1], static parts => parts[3], StringComparer.Ordinal);

        Assert.Equal(FrameworkTable().OrderBy(static entry => entry.Key, StringComparer.Ordinal), copy.OrderBy(static entry => entry.Key, StringComparer.Ordinal));
    }

    private static Dictionary<string, string> FrameworkTable()
    {
        object lookup = typeof(MediaTypeMap).GetField("s_extensionToMediaType", BindingFlags.NonPublic | BindingFlags.Static)?.GetValue(null)
            ?? throw new InvalidOperationException("MediaTypeMap no longer keeps its table in s_extensionToMediaType, so the comparison needs a new way to read it.");

        return Assert.IsType<Dictionary<string, string>>(lookup.GetType().GetProperty("Dictionary")?.GetValue(lookup));
    }
#endif
}
