namespace JwtAuthApi.Application.Abstractions.Validation;

public interface IPasswordPolicyValidator
{
    void ValidateOrThrow(string password);
}