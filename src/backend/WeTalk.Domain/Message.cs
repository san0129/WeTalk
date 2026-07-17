namespace WeTalk.Domain;

public sealed record Message(Guid Id, string Sender, string Content, DateTimeOffset SentAt);
