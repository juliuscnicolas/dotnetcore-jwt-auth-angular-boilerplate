using JwtAuthApi.Application.Features.Auth;
using MediatR;

namespace JwtAuthApi.Application.Features.Auth.Register;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string UserName,
    string FullName) : IRequest<AuthResponse>;