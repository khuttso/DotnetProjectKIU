namespace Lncp.Protocol;

public sealed class ConnectionClosedException : Exception
{
    public ConnectionClosedException(string message) : base(message)
    {
    }
}
