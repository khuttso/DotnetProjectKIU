using System.Net;
using System.Net.Sockets;
using System.Text;
using Lncp.Protocol;
using Lncp.Protocol.Messages;
using Microsoft.Extensions.Logging;

namespace Lncp.Initiator;

public sealed class DiscoveryBroadcaster(ILogger<DiscoveryBroadcaster> logger)
{
    public async Task BroadcastAsync(DiscoverMessage request, CancellationToken cancellationToken)
    {
        using var udp = new UdpClient { EnableBroadcast = true };

        var payload = Encoding.UTF8.GetBytes(MessageCodec.Encode(request));
        var target = new IPEndPoint(IPAddress.Broadcast, ProtocolConstants.DiscoveryPort);

        await udp.SendAsync(payload, target, cancellationToken);

        logger.LogInformation("Broadcast discovery for '{Recipient}' (request {RequestId}) on UDP {Port}.",
            request.RecipientNickname, request.RequestId, ProtocolConstants.DiscoveryPort);
    }
}
