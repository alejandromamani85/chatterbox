namespace ChatterBox.Abstractions;

public interface IChatHub
{
    Task SendMessage(string user, string message);
}