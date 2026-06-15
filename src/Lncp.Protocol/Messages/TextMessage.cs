using System.Text.Json.Serialization;

namespace Lncp.Protocol.Messages;

public sealed record TextMessage(int Seq, string Text) : IProtocolMessage
{
    [JsonIgnore]
    public MessageType Type => MessageType.Text;
}
