using ChatterBox.Abstractions;
using Microsoft.AspNetCore.SignalR;

namespace ChatterBox.Hubs;

public class ChatHub : Hub<IChatClient>, IChatHub
{
    public async Task SendMessage(string user, string message)
    {
        await Clients.All.ReceiveMessage(user, message);
    }
}