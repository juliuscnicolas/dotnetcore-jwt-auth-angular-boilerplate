using JwtAuthApi.Domain.Entities;

namespace JwtAuthApi.Application.Abstractions.Identity;

public interface IPasswordHasherService
{
    string HashPassword(ApplicationUser user, string password);

    bool VerifyPassword(ApplicationUser user, string hashedPassword, string providedPassword);
}