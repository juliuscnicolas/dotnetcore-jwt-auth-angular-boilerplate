using JwtAuthApi.Application.Abstractions.Auth;
using JwtAuthApi.Application.Abstractions.Identity;
using JwtAuthApi.Application.Abstractions.Persistence;
using JwtAuthApi.Application.Abstractions.Validation;
using JwtAuthApi.Domain.Common.Constants;
using JwtAuthApi.Domain.Entities;
using MediatR;

namespace JwtAuthApi.Application.Features.Auth.Register;

public class RegisterUserCommandHandler(
    IApplicationUserRepository userRepository,
    IPasswordHasherService passwordHasherService,
    IPasswordPolicyValidator passwordPolicyValidator,
    IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<RegisterUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        passwordPolicyValidator.ValidateOrThrow(request.Password);

        if (await userRepository.GetByEmailAsync(request.Email, cancellationToken) is not null)
        {
            throw new InvalidOperationException("A user with that email already exists.");
        }

        if (await userRepository.GetByUserNameAsync(request.UserName, cancellationToken) is not null)
        {
            throw new InvalidOperationException("A user with that username already exists.");
        }

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString("N"),
            Email = request.Email.Trim(),
            NormalizedEmail = request.Email.Trim().ToUpperInvariant(),
            UserName = request.UserName.Trim(),
            NormalizedUserName = request.UserName.Trim().ToUpperInvariant(),
            FullName = request.FullName.Trim(),
            EmailConfirmed = true,
            Roles = [ApplicationRoles.User]
        };

        user.PasswordHash = passwordHasherService.HashPassword(user, request.Password);

        await userRepository.CreateAsync(user, cancellationToken);

        return jwtTokenGenerator.GenerateToken(user, user.Roles);
    }
}