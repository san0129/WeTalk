using Microsoft.AspNetCore.SignalR;

namespace WeTalk.Api;

public sealed class ChatHub : Hub
{
    public Task SendMessage(string sender, string content) =>
        Clients.All.SendAsync("MessageReceived", sender, content, DateTimeOffset.UtcNow);
}
