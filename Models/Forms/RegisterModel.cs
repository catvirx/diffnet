using System.ComponentModel.DataAnnotations;
using Diffnet.Models.Validation;

namespace Diffnet.Models.Forms;

public class RegisterModel
{
    [ValidNickname]
    public string Nickname { get; set; } = string.Empty;

    [Required(ErrorMessage = "Username is required")]
    [MinLength(3, ErrorMessage = "Username must be at least 3 characters long")]
    [MaxLength(20, ErrorMessage = "Username mustn't be longer than 20 characters")]
    [RegularExpression(@"^[a-zA-Z0-9_.-]+$", ErrorMessage = "U can't use these characters in your username")]
    public string Username { get; set; } = string.Empty;
    
    [Required(ErrorMessage = "Password is required")]
    [MinLength(3, ErrorMessage = "Password must be at least 3 characters long")]
    [MaxLength(100, ErrorMessage = "Password mustn't be longer than 100 characters")]
    public string Password { get; set; } = string.Empty;
}