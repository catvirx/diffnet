namespace Diffnet.Models;

public class User
{
    public UInt64 Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    
    public UserProfile Profile { get; set; } = null!;
}