namespace JwtAuthApi.Application.Features.Auth;

public sealed record AuthResponse(
    string Token,
    DateTime ExpiresAtUtc,
    string UserId,
    string Email,
    string UserName,
    string FullName,
    IReadOnlyCollection<string> Roles);