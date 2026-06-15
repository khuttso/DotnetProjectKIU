using System.Text.Json.Serialization;

namespace Lncp.Protocol.Messages;

public sealed record CloseMessage(CloseReason Reason) : IProtocolMessage
{
    [JsonIgnore]
    public MessageType Type => MessageType.Close;
}
