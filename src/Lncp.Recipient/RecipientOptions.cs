namespace Lncp.Recipient;

public sealed class RecipientOptions
{
    public string Nickname { get; set; } = "recipient";

    // Skip the interactive "connect?" prompt and always agree (useful for testing).
    public bool AutoAccept { get; set; }
}
