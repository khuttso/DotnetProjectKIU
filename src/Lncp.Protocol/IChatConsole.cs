namespace Lncp.Protocol;

// Console abstraction so ChatSession doesn't talk to Console directly (also helps testing).
public interface IChatConsole
{
    Task<string?> ReadLineAsync(CancellationToken cancellationToken);

    void ShowIncoming(string sender, string text);

    void ShowNotice(string text);
}
