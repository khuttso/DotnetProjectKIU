using Lncp.Protocol.Messages;

namespace Lncp.Protocol;

// Runs the conversation after the handshake. Turns alternate: whoever has the
// turn sends one message and then waits for the other side to reply.
public sealed class ChatSession(IMessageChannel channel, IChatConsole console, string peerName)
{
    public async Task RunAsync(bool sendFirst, CancellationToken cancellationToken)
    {
        var myTurn = sendFirst;
        var seq = 0;

        while (!cancellationToken.IsCancellationRequested)
        {
            if (myTurn)
            {
                var input = await console.ReadLineAsync(cancellationToken);
                if (input is null || IsQuitCommand(input))
                {
                    await channel.SendAsync(new CloseMessage(CloseReason.UserQuit), cancellationToken);
                    console.ShowNotice("You closed the conversation.");
                    return;
                }

                await channel.SendAsync(new TextMessage(++seq, input), cancellationToken);
                myTurn = false;
            }
            else
            {
                var message = await channel.ReceiveAsync(cancellationToken);
                switch (message)
                {
                    case TextMessage text:
                        console.ShowIncoming(peerName, text.Text);
                        myTurn = true;
                        break;

                    case CloseMessage close:
                        console.ShowNotice($"'{peerName}' closed the conversation ({close.Reason}).");
                        return;

                    default:
                        await channel.SendAsync(new CloseMessage(CloseReason.ProtocolError), cancellationToken);
                        console.ShowNotice($"Unexpected {message.Type} message out of turn; closing.");
                        return;
                }
            }
        }
    }

    private static bool IsQuitCommand(string input)
        => input.Trim() is "/quit" or "/q";
}
