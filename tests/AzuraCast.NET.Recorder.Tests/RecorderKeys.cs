namespace AzuraCast.NET.Recorder.Tests;

/// <summary>
/// The keys that the tests of the recorder use, in the shape of an AzuraCast key that no server issued.
/// </summary>
internal static class RecorderKeys
{
    public const string ApiKey = "1a2b3c4d5e6f7a8b:00112233445566778899aabbccddeeff";
    public const string LimitedApiKey = "ffeeddccbbaa9988:77665544332211009988776655443322";
    public const string KeyShape = "^[0-9a-f]{16}:[0-9a-f]{32}$";
}
