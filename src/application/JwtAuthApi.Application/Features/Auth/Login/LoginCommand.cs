using JwtAuthApi.Application.Features.Auth;
using MediatR;

namespace JwtAuthApi.Application.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;