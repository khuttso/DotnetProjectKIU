using System.Net.Sockets;
using Lncp.Protocol;
using Lncp.Protocol.Messages;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Lncp.Recipient;

public sealed class RecipientWorker(
    IOptions<RecipientOptions> options,
    DiscoveryListener listener,
    IHostApplicationLifetime lifetime,
    ILogger<RecipientWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var opts = options.Value;
        logger.LogInformation("Listening for discovery as '{Nickname}' on UDP {Port}...",
            opts.Nickname, ProtocolConstants.DiscoveryPort);

        try
        {
            var request = await listener.WaitForMatchingAsync(opts.Nickname, stoppingToken);
            logger.LogInformation("Discovery from '{Initiator}' ({Ip}), request {RequestId}, deadline {Deadline:O}.",
                request.Message.InitiatorNickname, request.InitiatorAddress,
                request.Message.RequestId, request.Message.DeadlineUtc);

            if (!AskUserToConnect(request))
            {
                logger.LogInformation("Connection declined.");
                return;
            }

            using var channel = await ConnectAsync(request, stoppingToken);
            if (!await HandshakeAsync(channel, request, opts.Nickname, stoppingToken))
                return;

            logger.LogInformation("Session established with '{Initiator}'.", request.Message.InitiatorNickname);

            var console = new ConsoleChat(opts.Nickname);
            console.ShowNotice("Connected. Type /quit to end. Waiting for the first message...");
            var session = new ChatSession(channel, console, request.Message.InitiatorNickname);
            await session.RunAsync(sendFirst: false, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            // shutting down
        }
        catch (Exception ex) when (ex is ProtocolException or ConnectionClosedException or SocketException)
        {
            logger.LogError("Session aborted: {Reason}", ex.Message);
        }
        finally
        {
            lifetime.StopApplication();
        }
    }

    private bool AskUserToConnect(DiscoveredRequest request)
    {
        if (options.Value.AutoAccept)
            return true;

        Console.Write($"Connect to '{request.Message.InitiatorNickname}' ({request.InitiatorAddress})? [y/N]: ");
        var answer = Console.ReadLine();
        return string.Equals(answer?.Trim(), "y", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task<MessageChannel> ConnectAsync(DiscoveredRequest request, CancellationToken cancellationToken)
    {
        var client = new TcpClient();
        await client.ConnectAsync(request.InitiatorAddress, request.Message.TcpPort, cancellationToken);
        return new MessageChannel(client);
    }

    private async Task<bool> HandshakeAsync(MessageChannel channel, DiscoveredRequest request, string nickname, CancellationToken cancellationToken)
    {
        await channel.SendAsync(new HandshakeMessage(request.Message.RequestId, nickname), cancellationToken);

        var reply = await channel.ReceiveAsync(cancellationToken);
        if (reply is not HandshakeResponse response)
        {
            logger.LogWarning("Expected a handshake response but received {Type}. Closing.", reply.Type);
            return false;
        }

        if (!response.IsAccepted)
        {
            logger.LogWarning("Handshake rejected by initiator ({Reason}).", response.Reason);
            return false;
        }

        return true;
    }
}
