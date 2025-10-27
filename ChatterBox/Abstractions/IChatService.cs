namespace ChatterBox.Abstractions;

public interface IChatService
{
    Task StartAsync();
    Task SendMessageAsync(string user, string message);
    IDisposable OnMessageReceived(Action<string, string> handler);
}
