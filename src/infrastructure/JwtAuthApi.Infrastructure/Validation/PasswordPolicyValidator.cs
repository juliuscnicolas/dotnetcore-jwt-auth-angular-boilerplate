using JwtAuthApi.Application.Abstractions.Validation;

namespace JwtAuthApi.Infrastructure.Validation;

public class PasswordPolicyValidator : IPasswordPolicyValidator
{
    public void ValidateOrThrow(string password)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
        {
            errors.Add("Password must be at least 8 characters long.");
        }

        if (!password.Any(char.IsDigit))
        {
            errors.Add("Password must contain at least one digit.");
        }

        if (!password.Any(char.IsLower))
        {
            errors.Add("Password must contain at least one lowercase letter.");
        }

        if (errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join(" ", errors));
        }
    }
}