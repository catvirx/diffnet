using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace Diffnet.Models.Validation;

public class ValidNicknameAttribute : ValidationAttribute
{
    private int MaxLength { get; set; } = 32;
    
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string str || str.Length == 0)
            return ValidationResult.Success;
        
        string clean = str.Trim().Replace("\u2800", "").Replace("\u200B", "").Replace("\u3164", "");

        if (string.IsNullOrWhiteSpace(clean))
            return new ValidationResult("Никнейм должен содержать видимые символы");

        int visualLength = new StringInfo(str.Trim()).LengthInTextElements;
        if (visualLength > MaxLength)
            return new ValidationResult($"Name must contain the maximum of {MaxLength} characters");

        return ValidationResult.Success;
    }
}