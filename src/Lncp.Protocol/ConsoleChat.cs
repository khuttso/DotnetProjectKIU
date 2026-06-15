namespace Lncp.Protocol;

public sealed class ConsoleChat(string localName) : IChatConsole
{
    public async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
    {
        Console.Write($"{localName}> ");
        return await Task.Run(Console.ReadLine, cancellationToken);
    }

    public void ShowIncoming(string sender, string text) => Console.WriteLine($"{sender}> {text}");

    public void ShowNotice(string text) => Console.WriteLine($"* {text}");
}
