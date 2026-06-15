using Lncp.Initiator;
using Lncp.Protocol;
using Lncp.Protocol.Messages;

namespace Lncp.Tests;

public class HandshakeValidatorTests
{
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2026-06-15T12:00:00Z");

    private static DiscoverMessage Request(Guid id) =>
        new(id, "bob", "alice", 5000, Now.AddSeconds(30));

    [Fact]
    public void Accepts_ValidHandshake()
    {
        var id = Guid.NewGuid();
        var result = HandshakeValidator.Validate(Request(id), new HandshakeMessage(id, "bob"), Now);

        Assert.Equal(HandshakeStatus.Accepted, result.Status);
        Assert.Equal(HandshakeReason.Ok, result.Reason);
    }

    [Fact]
    public void Rejects_UnknownRequest()
    {
        var result = HandshakeValidator.Validate(
            Request(Guid.NewGuid()), new HandshakeMessage(Guid.NewGuid(), "bob"), Now);

        Assert.Equal(HandshakeStatus.Rejected, result.Status);
        Assert.Equal(HandshakeReason.UnknownRequest, result.Reason);
    }

    [Fact]
    public void Rejects_NicknameMismatch()
    {
        var id = Guid.NewGuid();
        var result = HandshakeValidator.Validate(Request(id), new HandshakeMessage(id, "carol"), Now);

        Assert.Equal(HandshakeReason.NicknameMismatch, result.Reason);
    }

    [Fact]
    public void Rejects_ExpiredDeadline()
    {
        var id = Guid.NewGuid();
        var afterDeadline = Now.AddSeconds(31);

        var result = HandshakeValidator.Validate(Request(id), new HandshakeMessage(id, "bob"), afterDeadline);

        Assert.Equal(HandshakeReason.DeadlineExpired, result.Reason);
    }
}
