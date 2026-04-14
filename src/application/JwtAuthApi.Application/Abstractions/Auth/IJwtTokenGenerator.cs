using JwtAuthApi.Application.Features.Auth;
using JwtAuthApi.Domain.Entities;

namespace JwtAuthApi.Application.Abstractions.Auth;

public interface IJwtTokenGenerator
{
    AuthResponse GenerateToken(ApplicationUser user, IReadOnlyCollection<string> roles);
}