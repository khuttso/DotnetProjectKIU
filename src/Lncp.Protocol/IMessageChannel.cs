using Lncp.Protocol.Messages;

namespace Lncp.Protocol;

public interface IMessageChannel
{
    Task SendAsync(IProtocolMessage message, CancellationToken cancellationToken);

    Task<IProtocolMessage> ReceiveAsync(CancellationToken cancellationToken);
}
