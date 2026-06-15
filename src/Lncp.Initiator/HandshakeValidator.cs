using Lncp.Protocol;
using Lncp.Protocol.Messages;

namespace Lncp.Initiator;

public static class HandshakeValidator
{
    public static HandshakeResponse Validate(DiscoverMessage request, HandshakeMessage handshake, DateTimeOffset now)
    {
        if (handshake.RequestId != request.RequestId)
            return Reject(handshake.RequestId, HandshakeReason.UnknownRequest);

        if (!string.Equals(handshake.Nickname, request.RecipientNickname, StringComparison.OrdinalIgnoreCase))
            return Reject(request.RequestId, HandshakeReason.NicknameMismatch);

        if (now > request.DeadlineUtc)
            return Reject(request.RequestId, HandshakeReason.DeadlineExpired);

        return new HandshakeResponse(request.RequestId, HandshakeStatus.Accepted, HandshakeReason.Ok);
    }

    private static HandshakeResponse Reject(Guid requestId, HandshakeReason reason)
        => new(requestId, HandshakeStatus.Rejected, reason);
}
