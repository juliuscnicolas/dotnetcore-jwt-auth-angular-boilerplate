namespace JwtAuthApi.Application.Features.Admin.GetUsers;

public sealed record AdminUserResponse(
    string UserId,
    string Email,
    string UserName,
    string FullName,
    IReadOnlyCollection<string> Roles);