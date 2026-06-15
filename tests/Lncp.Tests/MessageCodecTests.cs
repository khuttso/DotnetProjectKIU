using Lncp.Protocol;
using Lncp.Protocol.Messages;

namespace Lncp.Tests;

public class MessageCodecTests
{
    [Fact]
    public void Encode_UsesPrefixAndEnumWireValues()
    {
        var response = new HandshakeResponse(Guid.NewGuid(), HandshakeStatus.Rejected, HandshakeReason.DeadlineExpired);

        var line = MessageCodec.Encode(response);

        Assert.StartsWith("HSRESP ", line);
        Assert.Contains("\"status\":\"REJECTED\"", line);
        Assert.Contains("\"reason\":\"DEADLINE_EXPIRED\"", line);
    }

    [Fact]
    public void EncodeThenDecode_RoundTripsEveryMessageType()
    {
        var id = Guid.NewGuid();
        IProtocolMessage[] messages =
        [
            new DiscoverMessage(id, "bob", "alice", 5000, DateTimeOffset.Parse("2026-06-15T12:00:30Z")),
            new HandshakeMessage(id, "bob"),
            new HandshakeResponse(id, HandshakeStatus.Accepted, HandshakeReason.Ok),
            new TextMessage(1, "hello"),
            new CloseMessage(CloseReason.UserQuit)
        ];

        foreach (var message in messages)
        {
            var decoded = MessageCodec.Decode(MessageCodec.Encode(message));
            Assert.Equal(message, decoded);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("TEXTnospace")]
    [InlineData("BOGUS {}")]
    [InlineData("TEXT {not-json}")]
    public void Decode_RejectsMalformedLines(string line)
    {
        Assert.Throws<ProtocolException>(() => MessageCodec.Decode(line));
    }
}
