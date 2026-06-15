using System.Net.Sockets;
using System.Text;
using Lncp.Protocol.Messages;

namespace Lncp.Protocol;

// Reads and writes protocol messages over a TCP connection, one message per line.
public sealed class MessageChannel : IMessageChannel, IDisposable
{
    private readonly TcpClient _client;
    private readonly StreamReader _reader;
    private readonly StreamWriter _writer;

    public MessageChannel(TcpClient client)
    {
        _client = client;
        var stream = client.GetStream();
        _reader = new StreamReader(stream, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, 1024, leaveOpen: true);
        _writer = new StreamWriter(stream, new UTF8Encoding(false), 1024, leaveOpen: true)
        {
            AutoFlush = true,
            NewLine = ProtocolConstants.LineTerminator.ToString()
        };
    }

    public async Task SendAsync(IProtocolMessage message, CancellationToken cancellationToken)
    {
        var line = MessageCodec.Encode(message);
        await _writer.WriteLineAsync(line.AsMemory(), cancellationToken);
    }

    public async Task<IProtocolMessage> ReceiveAsync(CancellationToken cancellationToken)
    {
        var line = await _reader.ReadLineAsync(cancellationToken);
        if (line is null)
            throw new ConnectionClosedException("Connection closed by peer.");

        return MessageCodec.Decode(line);
    }

    public void Dispose()
    {
        _reader.Dispose();
        _writer.Dispose();
        _client.Dispose();
    }
}
