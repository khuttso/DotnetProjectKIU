using System.Text.Json.Serialization;

namespace Lncp.Protocol.Messages;

public sealed record DiscoverMessage(
    Guid RequestId,
    string RecipientNickname,
    string InitiatorNickname,
    int TcpPort,
    DateTimeOffset DeadlineUtc) : IProtocolMessage
{
    [JsonIgnore]
    public MessageType Type => MessageType.Discover;
}
