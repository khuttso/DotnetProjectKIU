using Lncp.Protocol;
using Lncp.Protocol.Messages;

namespace Lncp.Tests;

public class ChatSessionTests
{
    [Fact]
    public async Task QuitCommand_SendsCloseAndStops()
    {
        var channel = new FakeMessageChannel();
        var console = new FakeChatConsole("/quit");
        var session = new ChatSession(channel, console, "bob");

        await session.RunAsync(sendFirst: true, CancellationToken.None);

        var close = Assert.IsType<CloseMessage>(Assert.Single(channel.Sent));
        Assert.Equal(CloseReason.UserQuit, close.Reason);
    }

    [Fact]
    public async Task IncomingText_IsShownThenWeReply()
    {
        var channel = new FakeMessageChannel(new TextMessage(1, "hi alice"));
        var console = new FakeChatConsole("/quit");
        var session = new ChatSession(channel, console, "bob");

        await session.RunAsync(sendFirst: false, CancellationToken.None);

        Assert.Equal("bob: hi alice", Assert.Single(console.Incoming));
        Assert.IsType<CloseMessage>(Assert.Single(channel.Sent));
    }

    [Fact]
    public async Task IncomingClose_EndsWithoutSending()
    {
        var channel = new FakeMessageChannel(new CloseMessage(CloseReason.UserQuit));
        var console = new FakeChatConsole();
        var session = new ChatSession(channel, console, "bob");

        await session.RunAsync(sendFirst: false, CancellationToken.None);

        Assert.Empty(channel.Sent);
        Assert.Contains(console.Notices, n => n.Contains("closed the conversation"));
    }

    [Fact]
    public async Task UnexpectedMessage_SendsProtocolErrorClose()
    {
        // A handshake arriving mid-conversation is out of turn.
        var channel = new FakeMessageChannel(new HandshakeMessage(Guid.NewGuid(), "bob"));
        var console = new FakeChatConsole();
        var session = new ChatSession(channel, console, "bob");

        await session.RunAsync(sendFirst: false, CancellationToken.None);

        var close = Assert.IsType<CloseMessage>(Assert.Single(channel.Sent));
        Assert.Equal(CloseReason.ProtocolError, close.Reason);
    }
}
