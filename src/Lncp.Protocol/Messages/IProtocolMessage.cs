namespace Lncp.Protocol.Messages;

public interface IProtocolMessage
{
    MessageType Type { get; }
}
