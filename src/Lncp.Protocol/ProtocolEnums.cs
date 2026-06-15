namespace Lncp.Protocol;

public enum HandshakeStatus
{
    Accepted,
    Rejected
}

public enum HandshakeReason
{
    Ok,
    UnknownRequest,
    DeadlineExpired,
    NicknameMismatch
}

public enum CloseReason
{
    UserQuit,
    ProtocolError
}
