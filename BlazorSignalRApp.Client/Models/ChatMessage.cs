namespace BlazorSignalRApp.Client.Models;
public class ChatMessage
{
    public Guid Id { get; set; }

    public string User { get; set; } = "";

    public string Message { get; set; } = "";

    public bool IsRead { get; set; }

    public string? ReadBy { get; set; }

    public DateTime Timestamp { get; set; }
}
