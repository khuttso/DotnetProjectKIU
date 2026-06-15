namespace Lncp.Protocol;

public static class ProtocolConstants
{
    public const string Version = "1.0";

    // Well-known UDP port that recipients listen on for discovery broadcasts.
    public const int DiscoveryPort = 45000;

    // Every TCP message is a single line ending with this character.
    public const char LineTerminator = '\n';
}
