using JwtAuthApi.Application.Abstractions.Identity;
using JwtAuthApi.Application.Abstractions.Persistence;
using MediatR;

namespace JwtAuthApi.Application.Features.Auth.Profile;

public class GetCurrentUserQueryHandler(
    ICurrentUserService currentUserService,
    IApplicationUserRepository userRepository) : IRequestHandler<GetCurrentUserQuery, UserProfileResponse>
{
    public async Task<UserProfileResponse> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var userId = currentUserService.UserId;

        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new UnauthorizedAccessException("User context is unavailable.");
        }

        var user = await userRepository.GetByIdAsync(userId, cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException("User not found.");
        }

        return new UserProfileResponse(
            user.Id,
            user.Email,
            user.UserName,
            user.FullName,
            user.Roles);
    }
}