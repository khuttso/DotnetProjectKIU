using System.Text.Json;
using System.Text.Json.Serialization;
using Lncp.Protocol.Messages;

namespace Lncp.Protocol;

// Encodes messages to wire lines ("PREFIX {json}") and back. The prefix is kept
// outside the JSON body so a raw line stays easy to read.
public static class MessageCodec
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper) }
    };

    private const string DiscoverPrefix = "DISCOVER";
    private const string HandshakePrefix = "HANDSHAKE";
    private const string HandshakeResponsePrefix = "HSRESP";
    private const string TextPrefix = "TEXT";
    private const string ClosePrefix = "CLOSE";

    public static string Encode(IProtocolMessage message)
    {
        var prefix = PrefixFor(message.Type);
        var body = JsonSerializer.Serialize(message, message.GetType(), JsonOptions);
        return $"{prefix} {body}";
    }

    public static IProtocolMessage Decode(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            throw new ProtocolException("Empty protocol line.");

        var splitAt = line.IndexOf(' ');
        if (splitAt <= 0)
            throw new ProtocolException($"Malformed protocol line: '{line}'.");

        var prefix = line[..splitAt];
        var body = line[(splitAt + 1)..];

        try
        {
            return prefix switch
            {
                DiscoverPrefix => Deserialize<DiscoverMessage>(body),
                HandshakePrefix => Deserialize<HandshakeMessage>(body),
                HandshakeResponsePrefix => Deserialize<HandshakeResponse>(body),
                TextPrefix => Deserialize<TextMessage>(body),
                ClosePrefix => Deserialize<CloseMessage>(body),
                _ => throw new ProtocolException($"Unknown message prefix '{prefix}'.")
            };
        }
        catch (JsonException ex)
        {
            throw new ProtocolException($"Invalid JSON body for '{prefix}': {ex.Message}");
        }
    }

    private static T Deserialize<T>(string body)
        => JsonSerializer.Deserialize<T>(body, JsonOptions)
           ?? throw new ProtocolException("Message body deserialized to null.");

    private static string PrefixFor(MessageType type) => type switch
    {
        MessageType.Discover => DiscoverPrefix,
        MessageType.Handshake => HandshakePrefix,
        MessageType.HandshakeResponse => HandshakeResponsePrefix,
        MessageType.Text => TextPrefix,
        MessageType.Close => ClosePrefix,
        _ => throw new ProtocolException($"Unsupported message type '{type}'.")
    };
}
