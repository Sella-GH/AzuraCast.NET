using System.Text.Json;
using System.Text.Json.Nodes;

using AzuraCast.Api;
using AzuraCast.Api.Serialization;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

/// <summary>
/// The four settings of the backend configuration that hold a value of an enum or the empty text, in the answers and in the requests.
/// </summary>
public sealed class BackendSettingTests
{
    [Theory]
    [InlineData("", AzuraCastAudioProcessingMethod.NotSet)]
    [InlineData("none", AzuraCastAudioProcessingMethod.None)]
    [InlineData("master_me", AzuraCastAudioProcessingMethod.MasterMe)]
    public void TheAudioProcessingMethodIsReadAndSent(string wire, AzuraCastAudioProcessingMethod value)
    {
        string json = $$"""{"audio_processing_method":"{{wire}}"}""";
        AzuraCastStationBackendConfigurationRequest request = new() { AudioProcessingMethod = value };

        Assert.Equal(value, Read(json).AudioProcessingMethod);
        Assert.Equal(json, Write(request));
    }

    [Theory]
    [InlineData("", AzuraCastMasterMePreset.NotSet)]
    [InlineData("music_general", AzuraCastMasterMePreset.MusicGeneral)]
    [InlineData("ebu_r128", AzuraCastMasterMePreset.EbuR128)]
    public void TheMasterMePresetIsReadAndSent(string wire, AzuraCastMasterMePreset value)
    {
        string json = $$"""{"master_me_preset":"{{wire}}"}""";
        AzuraCastStationBackendConfigurationRequest request = new() { MasterMePreset = value };

        Assert.Equal(value, Read(json).MasterMePreset);
        Assert.Equal(json, Write(request));
    }

    [Fact]
    public void AMasterMePresetThatIsNullStaysNull()
    {
        AzuraCastStationBackendConfigurationRequest request = new() { MasterMePreset = null };

        Assert.Null(Read("""{"master_me_preset":null}""").MasterMePreset);
        Assert.Equal("""{"master_me_preset":null}""", Write(request));
    }

    [Theory]
    [InlineData("", AzuraCastCrossfadeMode.NotSet)]
    [InlineData("none", AzuraCastCrossfadeMode.Disabled)]
    [InlineData("smart", AzuraCastCrossfadeMode.Smart)]
    public void TheCrossfadeTypeIsReadAndSent(string wire, AzuraCastCrossfadeMode value)
    {
        string json = $$"""{"crossfade_type":"{{wire}}"}""";
        AzuraCastStationBackendConfigurationRequest request = new() { CrossfadeType = value };

        Assert.Equal(value, Read(json).CrossfadeType);
        Assert.Equal(json, Write(request));
    }

    [Theory]
    [InlineData("", AzuraCastStationBackendPerformanceMode.NotSet)]
    [InlineData("disabled", AzuraCastStationBackendPerformanceMode.Disabled)]
    [InlineData("less_cpu", AzuraCastStationBackendPerformanceMode.LessCpu)]
    public void ThePerformanceModeIsReadAndSent(string wire, AzuraCastStationBackendPerformanceMode value)
    {
        string json = $$"""{"performance_mode":"{{wire}}"}""";
        AzuraCastStationBackendConfigurationRequest request = new() { PerformanceMode = value };

        Assert.Equal(value, Read(json).PerformanceMode);
        Assert.Equal(json, Write(request));
    }

    [Theory]
    [InlineData("foo")]
    [InlineData("Smart")]
    public void AStationWithAnUnknownCrossfadeTypeReadsItAsNotSet(string wire)
    {
        AzuraCastStation station = ReadStation(wire);

        Assert.Equal(AzuraCastCrossfadeMode.NotSet, station.BackendConfig.CrossfadeType);
    }

    [Fact]
    public void AStationKeepsAKnownCrossfadeTypeOverARoundTrip()
    {
        AzuraCastStation station = ReadStation("smart");

        string written = JsonSerializer.Serialize(station, AzuraCastJsonContext.Default.AzuraCastStation);
        AzuraCastStation? again = JsonSerializer.Deserialize(written, AzuraCastJsonContext.Default.AzuraCastStation);

        Assert.Equal(AzuraCastCrossfadeMode.Smart, station.BackendConfig.CrossfadeType);
        Assert.Equal(AzuraCastCrossfadeMode.Smart, again?.BackendConfig.CrossfadeType);
    }

    [Fact]
    public void ASettingThatTheAnswerDoesNotHoldIsNotSet()
    {
        AzuraCastStationBackendConfiguration configuration = Read("{}");

        Assert.Equal(AzuraCastAudioProcessingMethod.NotSet, configuration.AudioProcessingMethod);
        Assert.Equal(AzuraCastCrossfadeMode.NotSet, configuration.CrossfadeType);
        Assert.Equal(AzuraCastStationBackendPerformanceMode.NotSet, configuration.PerformanceMode);
    }

    [Fact]
    public void TheSettingsAreSentInsideTheBodyOfAStation()
    {
        AzuraCastStationUpdateRequest request = new() { BackendConfig = new() { CrossfadeType = AzuraCastCrossfadeMode.NotSet, PerformanceMode = AzuraCastStationBackendPerformanceMode.Balanced } };

        Assert.Equal("""{"backend_config":{"crossfade_type":"","performance_mode":"balanced"}}""", JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationUpdateRequest));
    }

    private static AzuraCastStationBackendConfiguration Read(string json)
    {
        AzuraCastStationBackendConfiguration? configuration = JsonSerializer.Deserialize(json, AzuraCastJsonContext.Default.AzuraCastStationBackendConfiguration);
        Assert.NotNull(configuration);
        return configuration;
    }

    private static AzuraCastStation ReadStation(string crossfadeType)
    {
        JsonNode? recorded = JsonNode.Parse(FixtureFiles.Read("admin-station-1").Body ?? string.Empty);
        Assert.NotNull(recorded?["backend_config"]);
        recorded["backend_config"]!["crossfade_type"] = crossfadeType;

        AzuraCastStation? station = recorded.Deserialize(AzuraCastJsonContext.Default.AzuraCastStation);
        Assert.NotNull(station);
        return station;
    }

    private static string Write(AzuraCastStationBackendConfigurationRequest request)
        => JsonSerializer.Serialize(request, AzuraCastJsonContext.AzuraCastStationBackendConfigurationRequest);
}
