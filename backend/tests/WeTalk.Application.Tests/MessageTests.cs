using WeTalk.Application.Messages;

namespace WeTalk.Application.Tests;

public sealed class MessageTests
{
    [Fact]
    public void ChatMessagePreservesValues()
    {
        var sentAt = DateTimeOffset.UtcNow;
        var message = new ChatMessage("Ada", "Hello", sentAt);

        Assert.Equal("Ada", message.Sender);
        Assert.Equal("Hello", message.Content);
        Assert.Equal(sentAt, message.SentAt);
    }
}
