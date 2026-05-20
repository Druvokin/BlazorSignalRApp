using Microsoft.AspNetCore.SignalR;

namespace BlazorSignalRApp.Hubs;

public class ChatHub : Hub
{
    public async Task SendMessage(
        Guid id,
        string user,
        string message)
    {
        var timestamp = DateTime.UtcNow;

        await Clients.All.SendAsync(
            "ReceiveMessage",
            id,
            user,
            message,
            timestamp);
    }

    public async Task NotifyTyping(string user)
    {
        await Clients.Others.SendAsync("UserTyping", user);
    }

    public async Task ReadMessage(
        Guid messageId,
        string readByUser)
    {
        await Clients.All.SendAsync(
            "MessageRead",
            messageId,
            readByUser);
    }

    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(
            Context.ConnectionId,
            roomId);
    }
}