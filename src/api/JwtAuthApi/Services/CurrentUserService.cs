using System.Security.Claims;
using JwtAuthApi.Application.Abstractions.Identity;

namespace JwtAuthApi.Services;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string? UserId => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}