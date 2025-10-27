namespace ChatterBox.Models;

public record ChatMessage
{
    public required string User { get; init; }
    public required string Text { get; init; }
}