using System.ComponentModel.DataAnnotations;

namespace AuthenticationAutherizationAPI.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class NotWhitespaceAttribute : ValidationAttribute
{
    public NotWhitespaceAttribute()
    {
        ErrorMessage = "The {0} field cannot contain only whitespace.";
    }

    public override bool IsValid(object? value)
    {
        return value is string text && !string.IsNullOrWhiteSpace(text);
    }
}