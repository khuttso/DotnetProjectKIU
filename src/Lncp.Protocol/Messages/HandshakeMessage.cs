using System.Text.Json.Serialization;

namespace Lncp.Protocol.Messages;

public sealed record HandshakeMessage(Guid RequestId, string Nickname) : IProtocolMessage
{
    [JsonIgnore]
    public MessageType Type => MessageType.Handshake;
}
