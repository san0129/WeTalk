namespace WeTalk.Application.Messages;

public sealed record ChatMessage(string Sender, string Content, DateTimeOffset SentAt);
