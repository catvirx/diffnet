using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Diffnet.Models;

public class UserProfile
{   
    [Key, ForeignKey(nameof(User))]
    public UInt64 UserId { get; set; }

    public string Nickname { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }

    public User User { get; set; } = null!;
}