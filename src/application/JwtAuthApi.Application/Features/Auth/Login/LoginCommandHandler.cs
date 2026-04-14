using JwtAuthApi.Application.Abstractions.Auth;
using JwtAuthApi.Application.Abstractions.Identity;
using JwtAuthApi.Application.Abstractions.Persistence;
using MediatR;

namespace JwtAuthApi.Application.Features.Auth.Login;

public class LoginCommandHandler(
    IApplicationUserRepository userRepository,
    IPasswordHasherService passwordHasherService,
    IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (!passwordHasherService.VerifyPassword(user, user.PasswordHash, request.Password))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return jwtTokenGenerator.GenerateToken(user, user.Roles);
    }
}