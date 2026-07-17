using Microsoft.AspNetCore.SignalR;
using WeTalk.Application.Messages;

namespace WeTalk.Api.Hubs;

public sealed class ChatHub(ILogger<ChatHub> logger) : Hub
{
    public async Task SendMessage(string sender, string content)
    {
        var message = new ChatMessage(sender, content, DateTimeOffset.UtcNow);
        logger.LogInformation("Chat message received from {Sender}", sender);
        await Clients.All.SendAsync("messageReceived", message);
    }
}
