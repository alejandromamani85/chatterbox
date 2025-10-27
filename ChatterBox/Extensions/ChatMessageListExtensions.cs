using ChatterBox.Models;

namespace ChatterBox.Extensions;

public static class ChatMessageListExtensions
{
    public static void AddMessage(this List<ChatMessage> messages, ChatMessage msg, int maxMessages)
    {
        messages.Add(msg);
        if (messages.Count > maxMessages)
            messages.RemoveAt(0);
    }
}