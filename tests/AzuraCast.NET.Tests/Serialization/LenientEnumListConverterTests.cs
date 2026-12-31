using System.Text.Json;

using Xunit;

namespace AzuraCast.NET.Tests.Serialization;

public sealed class LenientEnumListConverterTests
{
    [Fact]
    public void ATokenThatIsNoArrayIsRejected()
        => Assert.Throws<JsonException>(static () => JsonSerializer.Deserialize("""{"flavours":"Sweet"}""", ConverterSampleContext.Default.FlavourHolder));
}
