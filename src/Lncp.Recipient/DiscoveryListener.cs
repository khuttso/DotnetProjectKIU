using System.Net;
using System.Net.Sockets;
using System.Text;
using Lncp.Protocol;
using Lncp.Protocol.Messages;
using Microsoft.Extensions.Logging;

namespace Lncp.Recipient;

public sealed record DiscoveredRequest(DiscoverMessage Message, IPAddress InitiatorAddress);

public sealed class DiscoveryListener(ILogger<DiscoveryListener> logger)
{
    public async Task<DiscoveredRequest> WaitForMatchingAsync(string myNickname, CancellationToken cancellationToken)
    {
        using var udp = CreateBoundClient();

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var received = await udp.ReceiveAsync(cancellationToken);
            var discover = TryParseDiscover(received.Buffer);
            if (discover is null)
                continue; // malformed datagram - drop silently

            if (!string.Equals(discover.RecipientNickname, myNickname, StringComparison.OrdinalIgnoreCase))
            {
                logger.LogDebug("Ignoring discovery addressed to '{Other}'.", discover.RecipientNickname);
                continue;
            }

            return new DiscoveredRequest(discover, received.RemoteEndPoint.Address);
        }
    }

    private static UdpClient CreateBoundClient()
    {
        // ReuseAddress lets several recipients listen on one machine while testing.
        var udp = new UdpClient();
        udp.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
        udp.Client.Bind(new IPEndPoint(IPAddress.Any, ProtocolConstants.DiscoveryPort));
        return udp;
    }

    private DiscoverMessage? TryParseDiscover(byte[] datagram)
    {
        try
        {
            var line = Encoding.UTF8.GetString(datagram);
            return MessageCodec.Decode(line) as DiscoverMessage;
        }
        catch (ProtocolException ex)
        {
            logger.LogDebug("Dropping malformed datagram: {Reason}", ex.Message);
            return null;
        }
    }
}
