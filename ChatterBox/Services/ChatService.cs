using ChatterBox.Abstractions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace ChatterBox.Services;

public class ChatService(NavigationManager navigationManager) : IChatService, IAsyncDisposable
{
    private readonly HubConnection _hubConnection = new HubConnectionBuilder()
        .WithUrl(navigationManager.ToAbsoluteUri("/chathub"))
        .Build();

    public async Task StartAsync()
    {
        await _hubConnection.StartAsync();
    }

    public async Task SendMessageAsync(string user, string message)
    {
        await _hubConnection.InvokeAsync("SendMessage", user, message);
    }

    public IDisposable OnMessageReceived(Action<string, string> handler)
    {
        return _hubConnection.On<string, string>("ReceiveMessage", handler);
    }

    public async ValueTask DisposeAsync()
    {
        await _hubConnection.DisposeAsync();
    }
}