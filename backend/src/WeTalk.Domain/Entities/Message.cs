namespace WeTalk.Domain.Entities;

public sealed class Message
{
    public Guid Id { get; set; }
    public required string Sender { get; set; }
    public required string Content { get; set; }
    public DateTimeOffset SentAt { get; set; }
}
