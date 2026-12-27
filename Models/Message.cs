namespace Diffnet.Models;

public class Message
{
    public UInt64 Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public UInt64 SenderId { get; set; }
    public User Sender { get; set; } = null!;
}