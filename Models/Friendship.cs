namespace Diffnet.Models;

public class Friendship
{
    public UInt64 Id { get; set; }
    
    public UInt64 SenderId { get; set; }
    public UserProfile Sender { get; set; }
    public UInt64 ReceiverId { get; set; }
    public UserProfile Receiver { get; set; }
    
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}