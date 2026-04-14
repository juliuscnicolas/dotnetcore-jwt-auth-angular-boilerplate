namespace JwtAuthApi.Application.Features.Auth.Profile;

public sealed record UserProfileResponse(
    string UserId,
    string Email,
    string UserName,
    string FullName,
    IReadOnlyCollection<string> Roles);