using ChatterBox.Abstractions;
using ChatterBox.Constants;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.SignalR.Client;

namespace ChatterBox.Services;

public class ChatService(NavigationManager navigationManager) : IChatService
{
    private readonly HubConnection _hubConnection = new HubConnectionBuilder().WithUrl(navigationManager.ToAbsoluteUri(HubRoutes.ChatHub)).Build();

    public async Task StartAsync()
    {
        await _hubConnection.StartAsync();
    }

    public async Task SendMessageAsync(string user, string message)
    {
        await _hubConnection.InvokeAsync(nameof(IChatHub.SendMessage), user, message);
    }

    public IDisposable OnMessageReceived(Func<string, string, Task> handler)
    {
        return _hubConnection.On(nameof(IChatClient.ReceiveMessage), handler);
    }

    public async ValueTask DisposeAsync()
    {
        await _hubConnection.DisposeAsync();
    }
}