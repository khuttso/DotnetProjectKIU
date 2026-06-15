using System.Text.Json.Serialization;

namespace Lncp.Protocol.Messages;

public sealed record HandshakeResponse(
    Guid RequestId,
    HandshakeStatus Status,
    HandshakeReason Reason) : IProtocolMessage
{
    [JsonIgnore]
    public MessageType Type => MessageType.HandshakeResponse;

    [JsonIgnore]
    public bool IsAccepted => Status == HandshakeStatus.Accepted;
}
