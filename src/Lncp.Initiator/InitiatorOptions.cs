namespace Lncp.Initiator;

public sealed class InitiatorOptions
{
    public string Nickname { get; set; } = "initiator";

    // Nickname of the partner we want to reach.
    public string RecipientNickname { get; set; } = "";

    // How long the recipient has to respond before the request expires.
    public int DeadlineSeconds { get; set; } = 30;
}
