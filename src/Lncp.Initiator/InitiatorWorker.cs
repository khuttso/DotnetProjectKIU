using System.Net;
using System.Net.Sockets;
using Lncp.Protocol;
using Lncp.Protocol.Messages;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Lncp.Initiator;

public sealed class InitiatorWorker(
    IOptions<InitiatorOptions> options,
    DiscoveryBroadcaster broadcaster,
    IHostApplicationLifetime lifetime,
    ILogger<InitiatorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var opts = options.Value;
        if (string.IsNullOrWhiteSpace(opts.RecipientNickname))
        {
            logger.LogError("No recipient nickname provided. Start with: --to <nickname>");
            lifetime.StopApplication();
            return;
        }

        var listener = new TcpListener(IPAddress.Any, 0);
        listener.Start();
        var tcpPort = ((IPEndPoint)listener.LocalEndpoint).Port;

        var request = new DiscoverMessage(
            Guid.NewGuid(),
            opts.RecipientNickname,
            opts.Nickname,
            tcpPort,
            DateTimeOffset.UtcNow.AddSeconds(opts.DeadlineSeconds));

        try
        {
            await broadcaster.BroadcastAsync(request, stoppingToken);
            logger.LogInformation("Listening on TCP {Port} for '{Recipient}' until {Deadline:O}.",
                tcpPort, opts.RecipientNickname, request.DeadlineUtc);

            using var tcpClient = await AcceptWithinDeadlineAsync(listener, request.DeadlineUtc, stoppingToken);
            if (tcpClient is null)
            {
                logger.LogWarning("No peer responded before the deadline.");
                return;
            }

            using var channel = new MessageChannel(tcpClient);
            if (!await CompleteHandshakeAsync(channel, request, stoppingToken))
                return;

            logger.LogInformation("Session established with '{Recipient}'.", opts.RecipientNickname);

            var console = new ConsoleChat(opts.Nickname);
            console.ShowNotice("Connected. Type /quit to end.");
            var session = new ChatSession(channel, console, opts.RecipientNickname);
            await session.RunAsync(sendFirst: true, stoppingToken);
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
            listener.Stop();
            lifetime.StopApplication();
        }
    }

    private async Task<bool> CompleteHandshakeAsync(MessageChannel channel, DiscoverMessage request, CancellationToken cancellationToken)
    {
        var incoming = await channel.ReceiveAsync(cancellationToken);
        if (incoming is not HandshakeMessage handshake)
        {
            logger.LogWarning("Expected a handshake but received {Type}. Closing.", incoming.Type);
            await channel.SendAsync(new CloseMessage(CloseReason.ProtocolError), cancellationToken);
            return false;
        }

        var response = HandshakeValidator.Validate(request, handshake, DateTimeOffset.UtcNow);
        await channel.SendAsync(response, cancellationToken);

        if (!response.IsAccepted)
        {
            logger.LogWarning("Handshake rejected ({Reason}).", response.Reason);
            return false;
        }

        return true;
    }

    private static async Task<TcpClient?> AcceptWithinDeadlineAsync(TcpListener listener, DateTimeOffset deadline, CancellationToken cancellationToken)
    {
        var remaining = deadline - DateTimeOffset.UtcNow;
        if (remaining <= TimeSpan.Zero)
            return null;

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(remaining);
        try
        {
            return await listener.AcceptTcpClientAsync(timeout.Token);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return null; // deadline elapsed with no connection
        }
    }
}
