namespace ChatterBox.Abstractions;

public interface IChatService :  IAsyncDisposable
{
    Task StartAsync();
    Task SendMessageAsync(string user, string message);
    IDisposable OnMessageReceived(Func<string, string, Task> handler);
}
