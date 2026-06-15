using Lncp.Protocol;
using Lncp.Protocol.Messages;

namespace Lncp.Tests;

internal sealed class FakeMessageChannel(params IProtocolMessage[] incoming) : IMessageChannel
{
    private readonly Queue<IProtocolMessage> _incoming = new(incoming);

    public List<IProtocolMessage> Sent { get; } = [];

    public Task SendAsync(IProtocolMessage message, CancellationToken cancellationToken)
    {
        Sent.Add(message);
        return Task.CompletedTask;
    }

    public Task<IProtocolMessage> ReceiveAsync(CancellationToken cancellationToken)
    {
        if (_incoming.Count == 0)
            throw new ConnectionClosedException("No more messages.");

        return Task.FromResult(_incoming.Dequeue());
    }
}

internal sealed class FakeChatConsole(params string?[] inputs) : IChatConsole
{
    private readonly Queue<string?> _inputs = new(inputs);

    public List<string> Incoming { get; } = [];
    public List<string> Notices { get; } = [];

    public Task<string?> ReadLineAsync(CancellationToken cancellationToken)
        => Task.FromResult(_inputs.Count > 0 ? _inputs.Dequeue() : null);

    public void ShowIncoming(string sender, string text) => Incoming.Add($"{sender}: {text}");

    public void ShowNotice(string text) => Notices.Add(text);
}
