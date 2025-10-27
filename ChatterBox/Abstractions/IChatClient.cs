namespace ChatterBox.Abstractions;

public interface IChatClient
{
    Task ReceiveMessage(string user, string message);
}